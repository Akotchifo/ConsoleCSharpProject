using OrderManagerConsole.Models;

namespace OrderManagerConsole.Interfaces;

public interface ICommandeService
{
    void Ajouter(Commande commande);

    List<Commande> ObtenirToutes();

    void Supprimer(int id);
}