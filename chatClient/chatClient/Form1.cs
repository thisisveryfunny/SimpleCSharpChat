using System.Net.Sockets;
using System.Text;
using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace chatClient
{
    public partial class Form1 : Form
    {
        //  private Guid _guid;
        private TcpClient _client;
        private const string _ipServeur = "10.10.211.30";
        private const int _portServeur = 3245;
        private NetworkStream _stream;

        // Petit conteneur pour stocker l'item avec sa couleur
        private class MessageItem
        {
            public string NomUtilisateur { get; set; }
            public string Message { get; set; }
            public Couleurs Couleur { get; set; }
            public override string ToString() => $"{NomUtilisateur} : {Message}";
        }

        public Form1()
        {
            InitializeComponent();

            // Configurer le ListBox pour dessin personnalisé
            listBox1.DrawMode = DrawMode.OwnerDrawFixed;
            listBox1.DrawItem += ListBox1_DrawItem;

            _client = new TcpClient();
            _client.Connect(_ipServeur, _portServeur);
            _stream = _client.GetStream();

            string nomMachine = Environment.MachineName.ToString();
            byte[] nomMachineBytes = Encoding.UTF8.GetBytes(nomMachine);
            _stream.Write(nomMachineBytes, 0, nomMachineBytes.Length);

            Thread workerThread = new Thread(new ThreadStart(EcouterMessages));
            workerThread.IsBackground = true;
            workerThread.Start();
        }

        ~Form1()
        {
            _stream?.Close();
            _client?.Close();
        }

        private async void EcouterMessages()
        {
            while (true)
            {
                byte[] buffer = new byte[1024];
                StringBuilder receivedData = new StringBuilder();

                int bytesRead;
                string nomUtilisateur;
                string message;
                Couleurs couleurs;
                do
                {
                    bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                        receivedData.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
                } while (_stream.DataAvailable);

                string[] split = receivedData.ToString().Split('¶', StringSplitOptions.RemoveEmptyEntries);
                nomUtilisateur = split[0];
                couleurs = (Couleurs)Enum.Parse(typeof(Couleurs), split[1]);
                message = split[2];

                // Toujours ajouter depuis le thread UI
                BeginInvoke((Action)(() =>
                {
                    listBox1.Items.Add(new MessageItem { NomUtilisateur = nomUtilisateur, Message = message, Couleur = couleurs });
                    // Optionnel: faire défiler automatiquement vers la fin
                    listBox1.TopIndex = listBox1.Items.Count - 1;
                }));

                await Task.Delay(500);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Connecter au serveur / s'auth
            string message = textBox1.Text;
            textBox1.Clear();
            EnvoyerMessage(message);
        }

        private void EnvoyerMessage(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            _stream.Write(data, 0, data.Length);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // Gestion du dessin des items
        private void ListBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            e.DrawBackground();

            var item = listBox1.Items[e.Index] as MessageItem;
            string text = item?.ToString() ?? listBox1.Items[e.Index].ToString();
            Color foreColor = item != null ? ColorFromCouleurs(item.Couleur) : listBox1.ForeColor;

            // Si sélectionné, utiliser la couleur de texte de sélection système
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                foreColor = SystemColors.HighlightText;
            }

            TextRenderer.DrawText(e.Graphics, text, e.Font, e.Bounds, foreColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            e.DrawFocusRectangle();
        }

        // Mapping de l'enum Couleurs vers System.Drawing.Color
        private static Color ColorFromCouleurs(Couleurs c) => c switch
        {
            Couleurs.Rouge => Color.Red,
            Couleurs.Vert => Color.Green,
            Couleurs.Bleu => Color.Blue,
            Couleurs.Jaune => Color.Gold,
            Couleurs.Orange => Color.Orange,
            Couleurs.Violet => Color.Purple,
            Couleurs.Rose => Color.HotPink,
            Couleurs.Noir => Color.Black,
            Couleurs.Gris => Color.Gray,
            _ => SystemColors.ControlText
        };
    }
}