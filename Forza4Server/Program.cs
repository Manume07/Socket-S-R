using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace Forza4Server
{
    class Program
    {
        static void Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("In attesa di due giocatori sulla porta 5000...");

            //Giocatore 1
            TcpClient c1 = listener.AcceptTcpClient();
            var s1 = c1.GetStream();
            var read1 = new StreamReader(s1);
            var write1 = new StreamWriter(s1) { AutoFlush = true };
            write1.WriteLine("INFO Sei connesso! Aspetto l'avversario...");

            //Giocatore 2
            TcpClient c2 = listener.AcceptTcpClient();
            var s2 = c2.GetStream();
            var read2 = new StreamReader(s2);
            var write2 = new StreamWriter(s2) { AutoFlush = true };

            //Scelti a caso chi è X e chi è O
            StreamWriter writeX, writeO;
            StreamReader readX, readO;

            if (new Random().Next(2) == 0)
            {
                writeX = write1;
                readX = read1;
                writeO = write2;
                readO = read2;
            }
            else
            {
                writeX = write2;
                readX = read2;
                writeO = write1;
                readO = read1;
            }

            writeX.WriteLine("INFO Sei il Giocatore X! Inizia tu.");
            writeO.WriteLine("INFO Sei il Giocatore O! Attendi il tuo turno.");

            //7 Liste per gestire le 7 diverse colonne 
            List<char> colonna1 = new List<char>();
            List<char> colonna2 = new List<char>();
            List<char> colonna3 = new List<char>();
            List<char> colonna4 = new List<char>();
            List<char> colonna5 = new List<char>();
            List<char> colonna6 = new List<char>();
            List<char> colonna7 = new List<char>();

            bool partitaInCorso = true;
            StreamWriter scrittoreAttivo = writeX;
            StreamReader lettoreAttivo = readX;
            StreamWriter scrittoreAttesa = writeO;
            char simboloCorrente = 'X';
            string messaggioAzione = "Partita iniziata! Nessuna mossa effettuata.";

            while (partitaInCorso)
            {
                Console.Clear();

                //Numeri el tabellone
                string grigliaTesto = "\n>>> " + messaggioAzione + " <<<\n\n   1   2   3   4   5   6   7\n";

                for (int riga = 5; riga >= 0; riga--)
                {
                    //Inizio la riga con un muro 
                    grigliaTesto += " |";

                    //Colonna 1
                    if (colonna1.Count > riga)
                    {
                        grigliaTesto += " " + colonna1[riga] + "  ";
                    }
                    else
                    {
                        grigliaTesto += " .  ";
                    }

                    //Colonna 2
                    if (colonna2.Count > riga)
                    {
                        grigliaTesto += " " + colonna2[riga] + "  ";
                    }
                    else
                    {
                        grigliaTesto += " .  ";
                    }

                    //Colonna 3
                    if (colonna3.Count > riga)
                    {
                        grigliaTesto += " " + colonna3[riga] + "  ";
                    }
                    else
                    {
                        grigliaTesto += " .  ";
                    }

                    //Colonna 4
                    if (colonna4.Count > riga)
                    {
                        grigliaTesto += " " + colonna4[riga] + "  ";
                    }
                    else
                    {
                        grigliaTesto += " .  ";
                    }

                    //Colonna 5
                    if (colonna5.Count > riga)
                    {
                        grigliaTesto += " " + colonna5[riga] + "  ";
                    }
                    else
                    {
                        grigliaTesto += " .  ";
                    }

                    //Colonna 6
                    if (colonna6.Count > riga)
                    {
                        grigliaTesto += " " + colonna6[riga] + "  ";
                    }
                    else
                    {
                        grigliaTesto += " .  ";
                    }

                    //Colonna 7
                    if (colonna7.Count > riga)
                    {
                        grigliaTesto += " " + colonna7[riga] + "  ";
                    }
                    else
                    {
                        grigliaTesto += " .  ";
                    }
                    grigliaTesto += "|\n";
                }
                //Parte bassa del tabellone
                grigliaTesto += " -----------------------------\n";

                Console.WriteLine("Tabellone attuale:\n" + grigliaTesto);

                //Mando un messaggio ad entrambi
                scrittoreAttivo.WriteLine("TURNO " + grigliaTesto + "\nTocca a te (" + simboloCorrente + ")! Scegli colonna (1-7):");
                scrittoreAttesa.WriteLine("ATTESA " + grigliaTesto + "\nAttendi la mossa di " + simboloCorrente + "...");
                string mossa = lettoreAttivo.ReadLine();
                Console.WriteLine("Il giocatore " + simboloCorrente + " ha scelto: " + mossa);
                if (!int.TryParse(mossa, out int colonnaScelta))
                {
                    colonnaScelta = 0;
                }
                bool mossaValida = false;
                switch (colonnaScelta)
                {
                    case 1:
                        if (colonna1.Count < 6)
                        {
                            colonna1.Add(simboloCorrente);
                            mossaValida = true;
                        }
                        break;
                    case 2:
                        if (colonna2.Count < 6)
                        {
                            colonna2.Add(simboloCorrente);
                            mossaValida = true;
                        }
                        break;
                    case 3:
                        if (colonna3.Count < 6)
                        {
                            colonna3.Add(simboloCorrente);
                            mossaValida = true;
                        }
                        break;
                    case 4:
                        if (colonna4.Count < 6)
                        {
                            colonna4.Add(simboloCorrente);
                            mossaValida = true;
                        }
                        break;
                    case 5:
                        if (colonna5.Count < 6)
                        {
                            colonna5.Add(simboloCorrente);
                            mossaValida = true;
                        }
                        break;
                    case 6:
                        if (colonna6.Count < 6)
                        {
                            colonna6.Add(simboloCorrente);
                            mossaValida = true;
                        }
                        break;
                    case 7:
                        if (colonna7.Count < 6)
                        {
                            colonna7.Add(simboloCorrente);
                            mossaValida = true;
                        }
                        break;
                }

                if (mossaValida == false)
                {
                    scrittoreAttivo.WriteLine("INFO Mossa non valida o colonna piena. Premi un tasto e riprova!");
                    continue; // Il continue blocca tutto e fa ripartire il while dall'inizio senza che però il turno cambi
                }
                //Controllo verticale
                for (int i = 0; i < 3; i++)
                {
                    if (colonna1.Count > i + 3 && colonna1[i] == simboloCorrente && colonna1[i + 1] == simboloCorrente && colonna1[i + 2] == simboloCorrente && colonna1[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna2.Count > i + 3 && colonna2[i] == simboloCorrente && colonna2[i + 1] == simboloCorrente && colonna2[i + 2] == simboloCorrente && colonna2[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna3.Count > i + 3 && colonna3[i] == simboloCorrente && colonna3[i + 1] == simboloCorrente && colonna3[i + 2] == simboloCorrente && colonna3[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna4.Count > i + 3 && colonna4[i] == simboloCorrente && colonna4[i + 1] == simboloCorrente && colonna4[i + 2] == simboloCorrente && colonna4[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna5.Count > i + 3 && colonna5[i] == simboloCorrente && colonna5[i + 1] == simboloCorrente && colonna5[i + 2] == simboloCorrente && colonna5[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna6.Count > i + 3 && colonna6[i] == simboloCorrente && colonna6[i + 1] == simboloCorrente && colonna6[i + 2] == simboloCorrente && colonna6[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna7.Count > i + 3 && colonna7[i] == simboloCorrente && colonna7[i + 1] == simboloCorrente && colonna7[i + 2] == simboloCorrente && colonna7[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                }
                //Controllo orizzontale
                for (int i = 0; i < 6; i++)
                {
                    if (colonna1.Count > i && colonna2.Count > i && colonna3.Count > i && colonna4.Count > i && colonna1[i] == simboloCorrente && colonna2[i] == simboloCorrente && colonna3[i] == simboloCorrente && colonna4[i] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna2.Count > i && colonna3.Count > i && colonna4.Count > i && colonna5.Count > i && colonna2[i] == simboloCorrente && colonna3[i] == simboloCorrente && colonna4[i] == simboloCorrente && colonna5[i] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna3.Count > i && colonna4.Count > i && colonna5.Count > i && colonna6.Count > i && colonna3[i] == simboloCorrente && colonna4[i] == simboloCorrente && colonna5[i] == simboloCorrente && colonna6[i] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna4.Count > i && colonna5.Count > i && colonna6.Count > i && colonna7.Count > i && colonna4[i] == simboloCorrente && colonna5[i] == simboloCorrente && colonna6[i] == simboloCorrente && colonna7[i] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                }

                //Controllo Diagonale /
                for (int i = 0; i < 3; i++) // i<3 perchè il massimo deve essere 4 
                {
                    if (colonna4.Count > i && colonna3.Count > i + 1 && colonna2.Count > i + 2 && colonna1.Count > i + 3 && colonna4[i] == simboloCorrente && colonna3[i + 1] == simboloCorrente && colonna2[i + 2] == simboloCorrente && colonna1[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna5.Count > i && colonna4.Count > i + 1 && colonna3.Count > i + 2 && colonna2.Count > i + 3 && colonna5[i] == simboloCorrente && colonna4[i + 1] == simboloCorrente && colonna3[i + 2] == simboloCorrente && colonna2[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna6.Count > i && colonna5.Count > i + 1 && colonna4.Count > i + 2 && colonna3.Count > i + 3 && colonna6[i] == simboloCorrente && colonna5[i + 1] == simboloCorrente && colonna4[i + 2] == simboloCorrente && colonna3[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna7.Count > i && colonna6.Count > i + 1 && colonna5.Count > i + 2 && colonna4.Count > i + 3 && colonna7[i] == simboloCorrente && colonna6[i + 1] == simboloCorrente && colonna5[i + 2] == simboloCorrente && colonna4[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                }

                //Controllo Diagonale \
                for (int i = 0; i < 3; i++) // i<3 perchè il massimo deve essere 4 
                {
                    if (colonna1.Count > i && colonna2.Count > i + 1 && colonna3.Count > i + 2 && colonna4.Count > i + 3 && colonna1[i] == simboloCorrente && colonna2[i + 1] == simboloCorrente && colonna3[i + 2] == simboloCorrente && colonna4[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna2.Count > i && colonna3.Count > i + 1 && colonna4.Count > i + 2 && colonna5.Count > i + 3 && colonna2[i] == simboloCorrente && colonna3[i + 1] == simboloCorrente && colonna4[i + 2] == simboloCorrente && colonna5[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna3.Count > i && colonna4.Count > i + 1 && colonna5.Count > i + 2 && colonna6.Count > i + 3 && colonna3[i] == simboloCorrente && colonna4[i + 1] == simboloCorrente && colonna5[i + 2] == simboloCorrente && colonna6[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                    if (colonna4.Count > i && colonna5.Count > i + 1 && colonna6.Count > i + 2 && colonna7.Count > i + 3 && colonna4[i] == simboloCorrente && colonna5[i + 1] == simboloCorrente && colonna6[i + 2] == simboloCorrente && colonna7[i + 3] == simboloCorrente)
                    {
                        partitaInCorso = false;
                        break;
                    }
                }

                if (partitaInCorso == false)
                {
                    // Vittoria
                    Console.WriteLine("\nFINE PARTITA! IL GIOCATORE " + simboloCorrente + " HA VINTO!");

                    string grigliaFinale = "\n>>> MOSSA VINCENTE: Il giocatore " + simboloCorrente + " ha scelto la colonna " + colonnaScelta + " <<<\n\n   1   2   3   4   5   6   7\n";
                    for (int riga = 5; riga >= 0; riga--)
                    {
                        grigliaFinale += " |";
                        if (colonna1.Count > riga) grigliaFinale += " " + colonna1[riga] + "  "; else grigliaFinale += " .  ";
                        if (colonna2.Count > riga) grigliaFinale += " " + colonna2[riga] + "  "; else grigliaFinale += " .  ";
                        if (colonna3.Count > riga) grigliaFinale += " " + colonna3[riga] + "  "; else grigliaFinale += " .  ";
                        if (colonna4.Count > riga) grigliaFinale += " " + colonna4[riga] + "  "; else grigliaFinale += " .  ";
                        if (colonna5.Count > riga) grigliaFinale += " " + colonna5[riga] + "  "; else grigliaFinale += " .  ";
                        if (colonna6.Count > riga) grigliaFinale += " " + colonna6[riga] + "  "; else grigliaFinale += " .  ";
                        if (colonna7.Count > riga) grigliaFinale += " " + colonna7[riga] + "  "; else grigliaFinale += " .  ";
                        grigliaFinale += "|\n";
                    }
                    grigliaFinale += " -----------------------------\n";

                    scrittoreAttivo.WriteLine("INFO \n" + grigliaFinale + "\n Hai vinto! Congratulazioni!");
                    scrittoreAttesa.WriteLine("INFO \n" + grigliaFinale + "\n Hai perso! Il giocatore " + simboloCorrente + " ha vinto!");

                    break;
                }

                messaggioAzione = "Ultima mossa: Il giocatore " + simboloCorrente + " ha scelto la colonna " + colonnaScelta;

                //Cambio turno ogni volta che finisce una persona di scrivere
                if (scrittoreAttivo == writeX)
                {
                    scrittoreAttivo = writeO;
                    lettoreAttivo = readO;
                    scrittoreAttesa = writeX;
                    simboloCorrente = 'O';
                }
                else
                {
                    scrittoreAttivo = writeX;
                    lettoreAttivo = readX;
                    scrittoreAttesa = writeO;
                    simboloCorrente = 'X';
                }
            }

            // righe per evitare che le finestre non si chiudano da sole 
            Console.WriteLine("\nSessione terminata. Premi INVIO per chiudere il server...");
            Console.ReadLine();
        }
    }
}