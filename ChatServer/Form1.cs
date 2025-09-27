using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        TcpListener server;
        TcpClient client;
        NetworkStream stream;
        Thread listenThread;

        public Form1()
        {
            InitializeComponent();
            StartServer();
        }

        void StartServer()
        {
            listenThread = new Thread(() =>
            {
                server = new TcpListener(IPAddress.Any, 5000);
                server.Start();
                client = server.AcceptTcpClient();
                stream = client.GetStream();
                AppendMessage("💡 Sunucu dinliyor...");

                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int byteCount = stream.Read(buffer, 0, buffer.Length);
                    string message = Encoding.UTF8.GetString(buffer, 0, byteCount);
                    AppendMessage("🟢 İstemci: " + message);
                }
            });
            listenThread.IsBackground = true;
            listenThread.Start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (client != null && stream != null && stream.CanWrite)
            {
                string response = textBox1.Text;
                byte[] data = Encoding.UTF8.GetBytes(response);
                stream.Write(data, 0, data.Length);
                AppendMessage("🔵 Sunucu: " + response);
                textBox1.Clear();
            }
        }

        private void AppendMessage(string message)
        {
            Invoke(new Action(() =>
            {
                textBox2.AppendText(message + Environment.NewLine);
            }));
        }
    }
}
