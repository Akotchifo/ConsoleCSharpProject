using OrderManagerConsole.Models;
using OrderManagerConsole.Interfaces;

namespace OrderManagerConsole.Utils;

public static class MenuHelper
{
    public static void AfficherMenuPrincipal()
    {
        Console.WriteLine("\n===== Gestion des Commandes =====");
        Console.WriteLine("1 - Gérer les produits");
        Console.WriteLine("2 - Gérer les clients");
        Console.WriteLine("3 - Gérer les commandes");
        Console.WriteLine("0 - Quitter");
        Console.Write("Choix : ");
    }

    public static void AfficherMenuEntite(string nomEntite)
    {
        Console.WriteLine($"\n===== Gestion des {nomEntite} =====");
        Console.WriteLine("1 - Ajouter");
        Console.WriteLine("2 - Voir tous");
        Console.WriteLine("3 - Modifier");
        Console.WriteLine("4 - Supprimer");
        Console.WriteLine("0 - Retour");
        Console.Write("Choix : ");
    }
}