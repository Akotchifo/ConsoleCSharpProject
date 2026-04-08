using OrderManagerConsole.Interfaces;
using OrderManagerConsole.Models;
using OrderManagerConsole.Repositories;

namespace OrderManagerConsole.Services;

public class ClientService : IClientService
{
    private readonly string _fichier = "clients.json";
    private readonly List<Client> _clients;

    public ClientService()
    {
        _clients = JsonRepository.Charger<Client>(_fichier);
    }

    public void Ajouter(Client client)
    {
        _clients.Add(client);
        JsonRepository.Sauvegarder(_fichier, _clients);
    }

    public List<Client> ObtenirTous() => _clients;

    public Client? ObtenirParId(int id) => _clients.FirstOrDefault(c => c.Id == id);

    public void Modifier(Client client)
    {
        var existing = ObtenirParId(client.Id);
        if (existing is null) return;
        existing.Nom = client.Nom;
        existing.Email = client.Email;
        JsonRepository.Sauvegarder(_fichier, _clients);
    }

    public void Supprimer(int id)
    {
        var client = ObtenirParId(id);
        if (client != null)
        {
            _clients.Remove(client);
            JsonRepository.Sauvegarder(_fichier, _clients);
        }
    }
}