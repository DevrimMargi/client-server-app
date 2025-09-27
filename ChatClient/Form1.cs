using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        TcpClient client;
        NetworkStream stream;
        StreamReader reader;
        StreamWriter writer;

        public Form1()
        {
            InitializeComponent();
            ConnectToServer();
        }

        private void ConnectToServer()
        {
            try
            {
                client = new TcpClient("127.0.0.1", 5000);
                stream = client.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                listBox1.Items.Add("Sunucuya bağlanıldı...");

                Thread dinleyici = new Thread(() =>
                {
                    while (true)
                    {
                        try
                        {
                            string gelen = reader.ReadLine();
                            if (gelen != null)
                            {
                                Invoke((MethodInvoker)(() =>
                                {
                                    listBox1.Items.Add(gelen);
                                }));
                            }
                        }
                        catch
                        {
                            break;
                        }
                    }
                });
                dinleyici.IsBackground = true;
                dinleyici.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucuya bağlanılamadı: " + ex.Message);
            }
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            string mesaj = txtMesaj.Text.Trim();
            if (!string.IsNullOrEmpty(mesaj))
            {
                try
                {
                    writer.WriteLine(mesaj);
                    listBox1.Items.Add("Sen: " + mesaj);
                    txtMesaj.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Mesaj gönderilemedi: " + ex.Message);
                }
            }
        }

        private void btnDosyaGonder_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Dosya Seç";
            ofd.Filter = "Tüm Dosyalar|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string yol = ofd.FileName;
                string ad = Path.GetFileName(yol);
                byte[] veri = File.ReadAllBytes(yol);

                try
                {
                    writer.WriteLine($"FILE:{ad}|{veri.Length}");
                    writer.Flush();

                    stream.Write(veri, 0, veri.Length);
                    stream.Flush();

                    listBox1.Items.Add("Sen: " + ad + " dosyası gönderildi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya gönderilemedi: " + ex.Message);
                }
            }
        }
    }
}
