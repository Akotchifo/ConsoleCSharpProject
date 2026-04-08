using OrderManagerConsole.Interfaces;
using OrderManagerConsole.Models;
using OrderManagerConsole.Repositories;

public class ProduitService : IProduitService
{
    private readonly string _fichier = "produits.json";
    private readonly List<Produit> _produits;

    public ProduitService()
    {
        _produits = JsonRepository.Charger<Produit>(_fichier);
    }

    public void Ajouter(Produit produit)
    {
        _produits.Add(produit);
        JsonRepository.Sauvegarder(_fichier, _produits);
    }

    public List<Produit> ObtenirTous() => _produits;

    public Produit? ObtenirParId(int id) => _produits.FirstOrDefault(p => p.Id == id);

    public void Modifier(Produit produit)
    {
        var existing = ObtenirParId(produit.Id);
        if (existing is null) return;
        existing.Nom = produit.Nom;
        existing.Prix = produit.Prix;
        existing.Stock = produit.Stock;
        JsonRepository.Sauvegarder(_fichier, _produits);
    }

    public void Supprimer(int id)
    {
        var produit = ObtenirParId(id);
        if (produit != null)
        {
            _produits.Remove(produit);
            JsonRepository.Sauvegarder(_fichier, _produits);
        }
    }
}