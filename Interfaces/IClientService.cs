using OrderManagerConsole.Models;

namespace OrderManagerConsole.Interfaces;

public interface IClientService
{
    void Ajouter(Client client);

    List<Client> ObtenirTous();

    Client? ObtenirParId(int id);

    void Modifier(Client client);

    void Supprimer(int id);
}