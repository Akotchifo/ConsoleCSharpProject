namespace OrderManagerConsole.Models;

public class Commande
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int ProduitId { get; set; }

    public int Quantite { get; set; }

    public DateTime Date { get; set; }
}