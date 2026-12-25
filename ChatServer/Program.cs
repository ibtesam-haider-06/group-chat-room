using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ChatServer
{
    class ClientInfo
    {
        public string Name { get; set; }
        public TcpClient TcpClient { get; set; }
        public StreamWriter Writer { get; set; }

        public ClientInfo(string name, TcpClient tcpClient, StreamWriter writer)
        {
            Name = name;
            TcpClient = tcpClient;
            Writer = writer;
        }
    }

    class Program
    {
        private const int Port = 9999;
        private const string LogFile = "chat_log.txt";

        private static readonly List<ClientInfo> clients = new List<ClientInfo>();
        private static readonly object clientsLock = new object();
        private static readonly object logLock = new object();

        static void Main(string[] args)
        {
            TcpListener? listener = null;

            try
            {
                listener = new TcpListener(IPAddress.Any, Port);
                listener.Start();
                Console.WriteLine($"Chat server started on port {Port}. Waiting for clients...");
                Console.WriteLine($"Chat log path: {Path.GetFullPath(LogFile)}");

                while (true)
                {
                    TcpClient tcpClient = listener.AcceptTcpClient();
                    Thread clientThread = new Thread(() => HandleClient(tcpClient));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine($"Socket error (is port {Port} already in use?): {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Server error: {ex.Message}");
            }
            finally
            {
                listener?.Stop();
            }
        }

        private static void HandleClient(TcpClient tcpClient)
        {
            ClientInfo? currentClient = null;
            string clientName = "Unknown";

            try
            {
                using NetworkStream stream = tcpClient.GetStream();
                using StreamReader reader = new StreamReader(stream, new UTF8Encoding(false));
                using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

                // First line must be NAME:<ClientName>
                string? firstLine = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(firstLine))
                {
                    return;
                }

                if (firstLine.StartsWith("NAME:", StringComparison.OrdinalIgnoreCase))
                {
                    clientName = firstLine.Substring(5).Trim();
                }
                else
                {
                    clientName = firstLine.Trim();
                }

                if (string.IsNullOrWhiteSpace(clientName))
                {
                    clientName = "Guest";
                }

                currentClient = new ClientInfo(clientName, tcpClient, writer);

                lock (clientsLock)
                {
                    clients.Add(currentClient);
                }

                Broadcast($"{clientName} joined.");

                // Listen for incoming messages from this client
                while (true)
                {
                    string? message = reader.ReadLine();
                    if (message == null)
                    {
                        break; // Client disconnected
                    }

                    string trimmed = message.Trim();
                    if (string.IsNullOrEmpty(trimmed))
                    {
                        continue;
                    }

                    if (trimmed.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    // Bonus command: /list shows currently connected users
                    if (trimmed.Equals("/list", StringComparison.OrdinalIgnoreCase))
                    {
                        SendOnlineList(currentClient);
                        continue;
                    }

                    Broadcast($"{clientName} >> {trimmed}");
                }
            }
            catch (IOException)
            {
                // Expected when a client abruptly closes its connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error with client {clientName}: {ex.Message}");
            }
            finally
            {
                bool wasRemoved = false;

                if (currentClient != null)
                {
                    lock (clientsLock)
                    {
                        wasRemoved = clients.Remove(currentClient);
                    }
                }

                if (wasRemoved)
                {
                    Broadcast($"{clientName} left.");
                }

                try
                {
                    tcpClient.Close();
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }

        private static void SendOnlineList(ClientInfo requester)
        {
            // Write inside the lock: Broadcast uses the same Writer from other threads
            lock (clientsLock)
            {
                string names = string.Join(", ", clients.Select(c => c.Name));

                try
                {
                    requester.Writer.WriteLine($"Online ({clients.Count}): {names}");
                }
                catch
                {
                    // Ignore if client disconnected mid-write
                }
            }
        }

        private static void Broadcast(string message)
        {
            Console.WriteLine(message);

            // Save every broadcast message to chat_log.txt
            lock (logLock)
            {
                try
                {
                    File.AppendAllText(LogFile, $"{message}{Environment.NewLine}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to write log: {ex.Message}");
                }
            }

            // Send to all connected clients safely
            lock (clientsLock)
            {
                foreach (ClientInfo client in clients)
                {
                    try
                    {
                        client.Writer.WriteLine(message);
                    }
                    catch
                    {
                        // Close only. The client's own thread then removes it and announces "left"
                        client.TcpClient.Close();
                    }
                }
            }
        }
    }
}
