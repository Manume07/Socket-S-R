using System;
using System.IO;
using System.Net.Sockets;

namespace Forza4Client
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                TcpClient client = new TcpClient("127.0.0.1", 5000);
                var stream = client.GetStream();
                var lettore = new StreamReader(stream);
                // AutoFlush = no buffering 
                var scrittore = new StreamWriter(stream) { AutoFlush = true };

                while (true)
                {
                    string messaggio = lettore.ReadLine();
                    if (messaggio == null) break;

                    Console.Clear();

                    if (messaggio.StartsWith("TURNO "))
                    {
                        Console.WriteLine(messaggio.Substring(6));
                        Console.Write("> ");
                        string mossa = Console.ReadLine();
                        scrittore.WriteLine(mossa);
                    }
                    else if (messaggio.StartsWith("ATTESA "))
                    {
                        Console.WriteLine(messaggio.Substring(7));
                    }
                    else if (messaggio.StartsWith("INFO "))
                    {
                        Console.WriteLine(messaggio.Substring(5));
                        Console.WriteLine("\nPremi un tasto per continuare...");
                        Console.ReadKey();
                    }
                }
            }
            catch
            {
                Console.WriteLine("Errore di connessione");
            }
        }
    }
}