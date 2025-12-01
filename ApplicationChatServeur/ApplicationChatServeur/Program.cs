using ApplicationChatServeur;

public class Program {
    static void Main(string[] args) {
        Serveur server = new Serveur();

        server.Start(3245);
    }
}