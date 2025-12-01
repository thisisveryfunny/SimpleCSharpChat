using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApplicationChatServeur
{
    public class Serveur
    {
        private TcpListener listener;
        private List<Client> clients = new List<Client>();
        List<string> usernames = new List<string>
        {
            "PixelVoyager",
            "NovaTrace",
            "EchoSpecter",
            "FrostByteX",
            "LumaShift",
            "IronQuill",
            "ShadowGlyph",
            "NebulaRider",
            "CircuitSparrow",
            "EmberPulse",
            "QuantumCoda",
            "VortexMuse",
            "ArcanePilot",
            "TwilightVector",
            "HexaNomad",
            "WhisperSaber",
            "FluxHarbor",
            "SolsticeRune",
            "CrystalDyno",
            "NovaHorizon"
        };

        public void Start(int port)
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"Serveur starter sur le port {port}\n\nEn attente de connexion...");

            Thread threadAccept = new Thread(AccepterClients);
            threadAccept.Start();
        }

        private void AccepterClients()
        {
            while (true)
            {
                try
                {
                    Random random = new Random();
                    TcpClient client = listener.AcceptTcpClient();
                    // lire le nom du pc du client qui se connecte.
                    NetworkStream _stream = client.GetStream();
                    byte[] buffer = new byte[1024];
                    int bytesRead;
                    StringBuilder receivedData = new StringBuilder();
                    do
                    {
                        bytesRead = _stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                            receivedData.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
                        
                    } while (_stream.DataAvailable);

                    string user = receivedData.ToString();

                    Client c = new Client(client, (Couleurs)random.Next(0, 10), user);
                    clients.Add(c);
                    Console.WriteLine($"Nouveau client connecté: [{c.username}] [{c.Id}]");

                    Thread clientThread = new Thread(() => HandleClient(client, c));
                    clientThread.Start();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Erreur lors de la connexion du client: {e.Message}");
                }
            }
        }

        

        private void HandleClient(TcpClient client, Client c)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];
            int bytesRead;

            try
            {
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string message = FiltrerMessage(Encoding.UTF8.GetString(buffer, 0, bytesRead));
                    Console.WriteLine($"Message reçu de [{c.username}]: {message}");

                    // Echo le message à tous les clients connectés
                    byte[] response = Encoding.UTF8.GetBytes($"{c.username}¶{c.couleur}¶{message}");
                    BroadcastMessage(response);
                    Console.WriteLine($"Envoi vers les clients: {message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur de communication avec le client {c.username}: {ex.Message}");
            }
            finally
            {
                stream.Close();
                client.Close();
                clients.Remove(c);
                Console.WriteLine($"{c.username} déconnecté.");
            }
        }

        private void BroadcastMessage(byte[] message)
        {
            foreach (var client in clients)
            {
                NetworkStream stream = client.TcpClient.GetStream();
                stream.Write(message, 0, message.Length);
            }
        }

        List<string> mauvaisMots = new List<string>()
        {
            "cave",
            "labubu",
            "con",
            "fdp",
            "enculé",
            "salope",
            "pute",
            "batard"
        };

        private string FiltrerMessage(string message) {
            foreach (var mot in mauvaisMots)
            {
                var regex = $"\\b{mot}\\b"; // mot entier
                message = Regex.Replace(message, regex, "***", RegexOptions.IgnoreCase);
            }

            return message;
        }
    }
}
