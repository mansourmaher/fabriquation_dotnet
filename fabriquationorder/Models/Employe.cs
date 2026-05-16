namespace FabricationDotNet.Models;

public class Employe
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Poste { get; set; } = string.Empty;
    public int? MachineAssigneeId { get; set; }
    public Machine? MachineAssignee { get; set; }
}