namespace MediLabo.Front.Models;

public class RisqueDto
{
    public required int PatId { get; set; }
    public required NiveauRisque Niveau { get; set; }
}