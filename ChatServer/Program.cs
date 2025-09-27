using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Collections.Generic;

namespace ChatServer
{
    class Program
    {
        static TcpClient client;
        static NetworkStream stream;
        static StreamReader reader;
        static StreamWriter writer;
        static List<string> gelenDosyalar = new List<string>();

        static void Main(string[] args)
        {
            TcpListener server = new TcpListener(IPAddress.Any, 5000);
            server.Start();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✅ Sunucu başlatıldı...");
            Console.ResetColor();

            client = server.AcceptTcpClient();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("🤝 Bir istemci bağlandı.");
            Console.ResetColor();

            stream = client.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream) { AutoFlush = true };

            // Gelen dosyaları koymak için klasör oluştur
            if (!Directory.Exists("ReceivedFiles"))
                Directory.CreateDirectory("ReceivedFiles");

            // 1) İstemciden gelenleri dinle
            Thread dinleThread = new Thread(Dinle);
            dinleThread.Start();

            // 2) Sunucudan yazı gönderme
            while (true)
            {
                string sunucuMesaji = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(sunucuMesaji))
                {
                    try
                    {
                        writer.WriteLine("Sunucu: " + sunucuMesaji);
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("Ben (Sunucu): " + sunucuMesaji);
                        Console.ResetColor();
                    }
                    catch
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("⚠️ İstemciye mesaj gönderilemedi.");
                        Console.ResetColor();
                        break;
                    }
                }
            }
        }

        static void Dinle()
        {
            try
            {
                while (true)
                {
                    string mesaj = reader.ReadLine();
                    if (mesaj == null) break;

                    if (mesaj.StartsWith("FILE:"))
                    {
                        string[] parca = mesaj.Substring(5).Split('|');
                        string dosyaAdi = parca[0];
                        int dosyaBoyutu = int.Parse(parca[1]);

                        byte[] buffer = new byte[dosyaBoyutu];
                        int okunan = 0;

                        while (okunan < dosyaBoyutu)
                        {
                            int read = stream.Read(buffer, okunan, dosyaBoyutu - okunan);
                            if (read == 0) break;
                            okunan += read;
                        }

                        string yol = Path.Combine("ReceivedFiles", dosyaAdi);
                        File.WriteAllBytes(yol, buffer);
                        string tamYol = Path.GetFullPath(yol);

                        gelenDosyalar.Add(dosyaAdi);

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"📎 [Dosya] {dosyaAdi} alındı.");
                        Console.WriteLine($"📂 Kaydedildi: {tamYol}");
                        Console.ResetColor();

                        writer.WriteLine($"Sunucu: 📥 {dosyaAdi} dosyası başarıyla alındı.");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("👤 [İstemci]: " + mesaj);
                        Console.ResetColor();
                    }
                }
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("⚠️ İstemci bağlantısı kesildi.");
                Console.ResetColor();
            }
        }
    }
}
