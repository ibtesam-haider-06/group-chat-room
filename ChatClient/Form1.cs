using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        private const int ServerPort = 9999;

        private TcpClient? tcpClient;
        private StreamReader? reader;
        private StreamWriter? writer;
        private bool isConnected = false;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConnect_Click(object? sender, EventArgs e)
        {
            if (isConnected)
            {
                await DisconnectAsync("Disconnected.");
                return;
            }

            string name = txtName.Text.Trim();
            string serverIp = txtServerIP.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                SetStatus("Please enter your name before connecting.", isError: true);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(serverIp))
            {
                SetStatus("Please enter the server IP address.", isError: true);
                txtServerIP.Focus();
                return;
            }

            btnConnect.Enabled = false;
            SetStatus($"Connecting to {serverIp}:{ServerPort}...", isError: false);

            try
            {
                tcpClient = new TcpClient();
                await tcpClient.ConnectAsync(serverIp, ServerPort);

                NetworkStream stream = tcpClient.GetStream();
                reader = new StreamReader(stream, new UTF8Encoding(false));
                writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

                // Send NAME:<User> as the first line
                await writer.WriteLineAsync($"NAME:{name}");

                isConnected = true;
                UpdateUiForConnection(connected: true);
                Text = $"Group Chat Room - {name}";
                SetStatus($"Connected to {serverIp}:{ServerPort} as {name}.", isError: false);
                txtMessage.Focus();

                // Start non-blocking receive loop
                _ = ReceiveMessagesAsync();
            }
            catch (SocketException)
            {
                CleanupConnection();
                UpdateUiForConnection(connected: false);
                SetStatus("Connection failed: Server is not running or unreachable.", isError: true);
            }
            catch (Exception ex)
            {
                CleanupConnection();
                UpdateUiForConnection(connected: false);
                SetStatus($"Connection error: {ex.Message}", isError: true);
            }
        }

        private async Task ReceiveMessagesAsync()
        {
            try
            {
                while (isConnected && reader != null)
                {
                    string? incoming = await reader.ReadLineAsync();
                    if (incoming == null)
                    {
                        break; // Server closed the connection
                    }

                    if (!IsDisposed)
                    {
                        lstChat.Items.Add(incoming);
                        lstChat.TopIndex = lstChat.Items.Count - 1;
                    }
                }
            }
            catch (IOException)
            {
                // Expected when socket closes during disconnect
            }
            catch (ObjectDisposedException)
            {
                // Expected if form or client was disposed
            }
            catch (Exception ex)
            {
                if (!IsDisposed && isConnected)
                {
                    SetStatus($"Receive error: {ex.Message}", isError: true);
                }
            }
            finally
            {
                if (isConnected && !IsDisposed)
                {
                    CleanupConnection();
                    UpdateUiForConnection(connected: false);
                    SetStatus("Disconnected from server.", isError: true);
                }
            }
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private async void txtMessage_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SendMessageAsync();
            }
        }

        private async Task SendMessageAsync()
        {
            if (!isConnected || writer == null)
            {
                SetStatus("Not connected to the server.", isError: true);
                return;
            }

            string message = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(message))
            {
                SetStatus("Cannot send an empty message.", isError: true);
                return;
            }

            try
            {
                await writer.WriteLineAsync(message);
                txtMessage.Clear();
                txtMessage.Focus();
                SetStatus($"Connected as {txtName.Text.Trim()}.", isError: false);

                if (message.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    await DisconnectAsync("You left the chat.");
                }
            }
            catch (Exception ex)
            {
                CleanupConnection();
                UpdateUiForConnection(connected: false);
                SetStatus($"Send failed (server disconnected): {ex.Message}", isError: true);
            }
        }

        private async Task DisconnectAsync(string statusMessage)
        {
            bool wasConnected = isConnected;
            isConnected = false;

            if (wasConnected && writer != null)
            {
                try
                {
                    await writer.WriteLineAsync("exit");
                }
                catch
                {
                    // Ignore if server is already gone
                }
            }

            CleanupConnection();

            if (!IsDisposed)
            {
                UpdateUiForConnection(connected: false);
                Text = "Group Chat Room Client";
                SetStatus(statusMessage, isError: false);
            }
        }

        private void CleanupConnection()
        {
            isConnected = false;

            try { writer?.Dispose(); } catch { }
            try { reader?.Dispose(); } catch { }
            try { tcpClient?.Close(); } catch { }

            writer = null;
            reader = null;
            tcpClient = null;
        }

        private void UpdateUiForConnection(bool connected)
        {
            txtName.Enabled = !connected;
            txtServerIP.Enabled = !connected;
            btnConnect.Enabled = true;
            btnConnect.Text = connected ? "Disconnect" : "Connect";
            txtMessage.Enabled = connected;
            btnSend.Enabled = connected;
        }

        private void SetStatus(string text, bool isError)
        {
            lblStatus.ForeColor = isError ? Color.Firebrick : Color.DarkGreen;
            lblStatus.Text = $"Status: {text}";
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (isConnected && writer != null)
            {
                isConnected = false;
                try
                {
                    writer.WriteLine("exit");
                }
                catch
                {
                    // Ignore write errors on exit
                }
            }

            CleanupConnection();
        }
    }
}
