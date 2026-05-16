namespace FabricationDotNet.Models;

public class OrdreFabrication
{
    public int Id { get; set; }
    public string Projet { get; set; } = string.Empty;
    public int Quantite { get; set; }
    public DateOnly Date { get; set; }
    public string Etat { get; set; } = string.Empty;
    public int? ProduitId { get; set; }
    public Produit? Produit { get; set; }
}