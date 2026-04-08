using OrderManagerConsole.Interfaces;
using OrderManagerConsole.Models;
using OrderManagerConsole.Repositories;

namespace OrderManagerConsole.Services;

public class CommandeService : ICommandeService
{
    private readonly string _fichier = "commandes.json";
    private readonly List<Commande> _commandes;

    public CommandeService()
    {
        _commandes = JsonRepository.Charger<Commande>(_fichier);
    }

    public void Ajouter(Commande commande)
    {
        _commandes.Add(commande);
        JsonRepository.Sauvegarder(_fichier, _commandes);
    }

    public List<Commande> ObtenirToutes() => _commandes;

    public void Supprimer(int id)
    {
        var commande = _commandes.FirstOrDefault(c => c.Id == id);
        if (commande != null)
        {
            _commandes.Remove(commande);
            JsonRepository.Sauvegarder(_fichier, _commandes);
        }
    }
}