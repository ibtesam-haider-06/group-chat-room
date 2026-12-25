"""Tests a running ChatServer on 127.0.0.1:9999. Start the server first, then run:
    python stress_test.py 1    normal use and 60 sudden disconnects
    python stress_test.py 2    /list during heavy chat
"""
import socket, struct, threading, time, re, sys
H=('127.0.0.1',9999)
class C:
    def __init__(s,n,first=None):
        s.n=n; s.k=socket.create_connection(H); s.lines=[]; s.buf=b''
        s.send(first if first is not None else 'NAME:'+n); s.t=threading.Thread(target=s.rd,daemon=True); s.t.start()
    def send(s,m): s.k.sendall((m+'\r\n').encode())
    def rd(s):
        try:
            while True:
                d=s.k.recv(65536)
                if not d: break
                s.buf+=d
                *ls,s.buf=s.buf.split(b'\n'); s.lines+=[l.rstrip(b'\r').decode('utf8','replace') for l in ls]
        except OSError: pass
    def rst(s):
        s.k.setsockopt(socket.SOL_SOCKET,socket.SO_LINGER,struct.pack('hh',1,0)); s.k.close()
    def wait(s,f,t=3):
        e=time.time()+t
        while time.time()<e:
            if any(f(l) for l in list(s.lines)): return True
            time.sleep(.01)
        return False
def out(n,ok,x=''): print(('PASS ' if ok else 'FAIL ')+n,x,flush=True)
part=sys.argv[1]
def spam(c,m):
    while not stop:
        try: c.send(m)
        except OSError: return
if part=='1':
    a=C('Alpha'); a.wait(lambda l:l=='Alpha joined.')
    b=C('Beta'); out('join is broadcast',a.wait(lambda l:l=='Beta joined.'))
    b.send('hello all'); out('message reaches everyone incl. sender',a.wait(lambda l:l=='Beta >> hello all') and b.wait(lambda l:l=='Beta >> hello all'))
    a.send('/list'); out('/list',a.wait(lambda l:l=='Online (2): Alpha, Beta')); time.sleep(.2)
    out('/list is private',not any('Online' in l for l in b.lines))
    b.send('   '); b.send(''); a.send('salam سلام 🙂'); out('unicode',b.wait(lambda l:l=='Alpha >> salam سلام 🙂')); out('blank lines ignored',not any(l.startswith('Beta >>') and l!='Beta >> hello all' for l in a.lines))
    b.send('EXIT'); out('exit announces left',a.wait(lambda l:l=='Beta left.'))
    g=C('',''); time.sleep(.3); out('empty first line rejected',not a.wait(lambda l:'Guest' in l,.3))
    g=C('','NAME:   '); out('blank name becomes Guest',a.wait(lambda l:l=='Guest joined.')); g.rst()
    # 1. abrupt disconnects while others are chatting -> "left" must always appear
    stop=False
    def spam(c,m):
        while not stop:
            try: c.send(m)
            except OSError: return
    ths=[threading.Thread(target=spam,args=(a,'x'),daemon=True)]; [t.start() for t in ths]
    N=60; names=[f'Drop{i}' for i in range(N)]
    for n in names:
        c=C(n); c.wait(lambda l:l==n+' joined.'); c.rst()
    time.sleep(2); stop=True; time.sleep(2)
    s=set(a.lines); miss=[n for n in names if n+' left.' not in s]
    out(f'abrupt disconnect: "left" announced {N-len(miss)}/{N}',not miss)
else:
    # 2. /list replies racing with broadcasts on one writer
    stop=False; c=C('Lister'); ds=[C(f'Talker{i}') for i in range(3)]; time.sleep(.5)
    for d in ds: threading.Thread(target=spam,args=(d,'talk '+'z'*60),daemon=True).start()
    threading.Thread(target=spam,args=(c,'/list'),daemon=True).start()
    time.sleep(5); stop=True
    ds[0].send('END'); end=c.wait(lambda l:l=='Talker0 >> END',30)
    L=list(c.lines); bad=[l for l in L if not re.fullmatch(r'Online \(\d+\): [\w, ]+|Talker\d >> (talk z{60}|END)|\w+ (joined|left)\.',l)]
    out(f'/list race: {len(bad)} damaged of {len(L)} lines ({sum(l.startswith("Online") for l in L)} list replies)',not bad,repr(bad[:3])[:260])
    out('lister still receives messages afterwards',end)
    p=C('Probe'); out('server still accepts clients',p.wait(lambda l:l=='Probe joined.',10))
