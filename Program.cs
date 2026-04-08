using OrderManagerConsole.Models;
using OrderManagerConsole.Services;
using OrderManagerConsole.Interfaces;
using OrderManagerConsole.Utils;

var produitService = new ProduitService();
var clientService = new ClientService();
var commandeService = new CommandeService();

bool quitter = false;

while (!quitter)
{
    MenuHelper.AfficherMenuPrincipal();
    var choix = Console.ReadLine();

    switch (choix)
    {
        case "1":
            GererProduit(produitService);
            break;
        case "2":
            GererClient(clientService);
            break;
        case "3":
            GererCommande(commandeService, produitService, clientService);
            break;
        case "0":
            quitter = true;
            break;
        default:
            Console.WriteLine("Choix invalide !");
            break;
    }
}

// --- Méthodes locales pour gérer chaque entité ---

void GererProduit(IProduitService service)
{
    bool retour = false;
    while (!retour)
    {
        MenuHelper.AfficherMenuEntite("Produits");
        var choix = Console.ReadLine();
        switch (choix)
        {
            case "1": // Ajouter
                Console.Write("Nom : "); 
                var nom = Console.ReadLine()!;
                Console.Write("Prix : "); 
                var prix = double.Parse(Console.ReadLine()!);
                Console.Write("Stock : "); 
                var stock = int.Parse(Console.ReadLine()!);
                int id = service.ObtenirTous().Count + 1;
                service.Ajouter(new Produit { Id = id, Nom = nom, Prix = prix, Stock = stock });
                Console.WriteLine("Produit ajouté !");
                break;
            case "2": // Voir tous
                var produits = service.ObtenirTous();
                foreach (var p in produits)
                    Console.WriteLine($"{p.Id} - {p.Nom} - {p.Prix}€ - Stock: {p.Stock}");
                break;
            case "0":
                retour = true;
                break;
            default:
                Console.WriteLine("Choix invalide !");
                break;
        }
    }
}

// GererClient et GererCommande sont similaires : on peut les ajouter ensuite

// ===== Gestion Clients =====
void GererClient(IClientService service)
{
    bool retour = false;
    while (!retour)
    {
        MenuHelper.AfficherMenuEntite("Clients");
        var choix = Console.ReadLine();
        switch (choix)
        {
            case "1": // Ajouter
                Console.Write("Nom : "); var nom = Console.ReadLine()!;
                Console.Write("Email : "); var email = Console.ReadLine()!;
                int id = service.ObtenirTous().Count + 1;
                service.Ajouter(new Client { Id = id, Nom = nom, Email = email });
                Console.WriteLine("Client ajouté !");
                break;
            case "2": // Voir tous
                var clients = service.ObtenirTous();
                foreach (var c in clients)
                    Console.WriteLine($"{c.Id} - {c.Nom} - {c.Email}");
                break;
            case "0":
                retour = true;
                break;
            default:
                Console.WriteLine("Choix invalide !");
                break;
        }
    }
}

// ===== Gestion Commandes =====
void GererCommande(ICommandeService commandeService, IProduitService produitService, IClientService clientService)
{
    bool retour = false;
    while (!retour)
    {
        MenuHelper.AfficherMenuEntite("Commandes");
        var choix = Console.ReadLine();
        switch (choix)
        {
            case "1": // Ajouter
                // Choisir Client
                var clients = clientService.ObtenirTous();
                if (clients.Count == 0) { Console.WriteLine("Aucun client disponible !"); break; }
                Console.WriteLine("Clients disponibles :");
                foreach (var c in clients) Console.WriteLine($"{c.Id} - {c.Nom}");
                Console.Write("ClientId : "); int clientId = int.Parse(Console.ReadLine()!);

                // Choisir Produit
                var produits = produitService.ObtenirTous();
                if (produits.Count == 0) { Console.WriteLine("Aucun produit disponible !"); break; }
                Console.WriteLine("Produits disponibles :");
                foreach (var p in produits) Console.WriteLine($"{p.Id} - {p.Nom} - Stock: {p.Stock}");
                Console.Write("ProduitId : "); int produitId = int.Parse(Console.ReadLine()!);

                Console.Write("Quantité : "); int quantite = int.Parse(Console.ReadLine()!);

                // Vérification stock
                var produit = produitService.ObtenirParId(produitId);
                if (produit == null || produit.Stock < quantite)
                {
                    Console.WriteLine("Stock insuffisant !");
                    break;
                }

                produit.Stock -= quantite; // mise à jour stock
                int id = commandeService.ObtenirToutes().Count + 1;
                commandeService.Ajouter(new Commande
                {
                    Id = id,
                    ClientId = clientId,
                    ProduitId = produitId,
                    Quantite = quantite,
                    Date = DateTime.Now
                });
                Console.WriteLine("Commande ajoutée !");
                break;

            case "2": // Voir toutes
                var commandes = commandeService.ObtenirToutes();
                foreach (var com in commandes)
                {
                    var cli = clientService.ObtenirParId(com.ClientId);
                    var prod = produitService.ObtenirParId(com.ProduitId);
                    Console.WriteLine($"{com.Id} - {cli?.Nom} - {prod?.Nom} x{com.Quantite} - {com.Date}");
                }
                break;

            case "3": // Supprimer
                Console.Write("Id commande à supprimer : "); int supId = int.Parse(Console.ReadLine()!);
                commandeService.Supprimer(supId);
                Console.WriteLine("Commande supprimée !");
                break;

            case "0":
                retour = true;
                break;
            default:
                Console.WriteLine("Choix invalide !");
                break;
        }
    }


}