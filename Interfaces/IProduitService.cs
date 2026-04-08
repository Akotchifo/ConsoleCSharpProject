using OrderManagerConsole.Models;

namespace OrderManagerConsole.Interfaces;

public interface IProduitService
{
    void Ajouter(Produit produit);

    List<Produit> ObtenirTous();

    Produit? ObtenirParId(int id);

    void Modifier(Produit produit);

    void Supprimer(int id);
}