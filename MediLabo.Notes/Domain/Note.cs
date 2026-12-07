namespace MediLabo.Notes.Domain;

public class Note
{
    public string Id { get; set; } = null!;
    public required int PatId { get; set; }
    public required string Texte { get; set; }
}
