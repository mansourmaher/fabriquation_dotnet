namespace FabricationDotNet.Models;

public class Machine
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Etat { get; set; } = string.Empty;
    public DateOnly DerniereMaintenance { get; set; }
}