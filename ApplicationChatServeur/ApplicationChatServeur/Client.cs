using System.Drawing;
using System.Net;
using System.Net.Sockets;

namespace ApplicationChatServeur
{
    public class Client
    {
        public TcpClient TcpClient { get; set; }
        public Guid Id { get; set; } = Guid.NewGuid();
        public Couleurs couleur { get; set; }
        public string username { get; set; }

        public Client(TcpClient tcpClient, Couleurs _couleur, string _username) {
            TcpClient = tcpClient;
            couleur = _couleur;
            username = _username;// + $"_{Id.ToString().Substring(0,4)}";
        }
    }
}
