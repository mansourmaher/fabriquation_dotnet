using System.ComponentModel.DataAnnotations;

namespace FabricationDotNet.Models;

public class Produit
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(100, ErrorMessage = "Max 100 caractères")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le type est obligatoire")]
    public string Type { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Le stock doit être positif")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Le fournisseur est obligatoire")]
    public string Fournisseur { get; set; } = string.Empty;
}