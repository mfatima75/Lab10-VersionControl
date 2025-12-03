using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoffeeBotClient
{
    public partial class Form1 : Form
    {
        private TcpClient client;
        private StreamReader reader;
        private StreamWriter writer;
        private CancellationTokenSource cts;

        public Form1()
        {
            InitializeComponent();
            ConnectToServerAsync();
        }

        private async Task ConnectToServerAsync()
        {
            try
            {
                client = new TcpClient();
                await client.ConnectAsync("127.0.0.1", 8888);

                var stream = client.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                AppendTextToChat("Connected to CoffeeBot!");

                cts = new CancellationTokenSource();
                _ = ListenForMessagesAsync(cts.Token); // fire-and-forget
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to server: " + ex.Message);
            }
        }

        private async Task ListenForMessagesAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && client.Connected)
                {
                    string line = await reader.ReadLineAsync();
                    if (line == null) break;

                    Invoke(new Action(() => AppendTextToChat(line)));
                }
            }
            catch (IOException)
            {
                Invoke(new Action(() => AppendTextToChat("Disconnected from server.")));
            }
            finally
            {
                Invoke(new Action(() => AppendTextToChat("Connection closed.")));
            }
        }

        private async void SendMessageToServer(string message)
        {
            if (writer == null || string.IsNullOrWhiteSpace(message)) return;

            try
            {
                AppendTextToChat($"You >> {message}");
                await writer.WriteLineAsync(message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Send error: " + ex.Message);
            }
        }

        private void AppendTextToChat(string text)
        {
            if (textBoxChat.TextLength == 0)
                textBoxChat.Text = text;
            else
                textBoxChat.AppendText(Environment.NewLine + text);

            textBoxChat.SelectionStart = textBoxChat.Text.Length;
            textBoxChat.ScrollToCaret();
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            var msg = textBoxInput.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            SendMessageToServer(msg);
            textBoxInput.Clear();
            textBoxInput.Focus();
        }

        private void textBoxInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                buttonSend_Click(this, EventArgs.Empty);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                cts?.Cancel();
            }
            catch { }

            try { reader?.Close(); } catch { }
            try { writer?.Close(); } catch { }
            try { client?.Close(); } catch { }
        }
    }
}
