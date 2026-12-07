namespace MediLabo.Notes.Models;

public class NoteDto
{
    public required string Id { get; set; }
    public required int PatId { get; set; }
    public required string Texte { get; set; }
}