# TCP Group Chat Room

| Name | Enrollment |
|---|---|
| Ibtesam Haider Cheema | 02-136232-020 |
| Muhammad Umar Aftab | Team member |
| Usman Qureshi | Team member |

BS Artificial Intelligence, Bahria University Karachi Campus · **[Project report (PDF)](<TCP Group Chat Room - Ibtesam Haider Cheema - 02-136232-020.pdf>)**

A multi-user chat over TCP, written in C# and .NET 8: a multithreaded console
server and a Windows Forms client. Final project for the Parallel and Distributed
Computing lab, Fall 2026.

## Features

- Many people can chat at the same time; every message goes to everyone
- "Joined" and "left" announcements, including when a client disconnects suddenly
- `/list` shows who is online, only to the person who asked
- `exit` leaves the chat
- Every message is saved to `chat_log.txt`
- The client stays responsive while waiting, using `async` and `await`

## Run it

Needs Windows and the .NET 8 SDK.

```
dotnet run --project ChatServer
dotnet run --project ChatClient
```

Start the server first, then open one client per person. Enter a name and the
server's IP address (`127.0.0.1` on the same computer). The server uses port 9999.

## How it works

| Part | Idea |
|---|---|
| One thread per client | The server accepts a connection and hands it to its own thread |
| Shared client list | Protected by a `lock`, so threads never change it together |
| Protocol | One line of UTF-8 text per message; the first line is `NAME:<name>` |

## Tests

With the server running:

```
python Tests/stress_test.py 1
python Tests/stress_test.py 2
```

Part 1 checks normal use and 60 sudden disconnects. Part 2 checks `/list` during
heavy chat.

## Team

- Muhammad Umar Aftab: server
- Usman Qureshi: Windows Forms client
- [Ibtesam Haider Cheema](https://github.com/ibtesam-haider-06): testing, report and video
