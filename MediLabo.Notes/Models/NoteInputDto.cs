using System.ComponentModel.DataAnnotations;

namespace MediLabo.Notes.Models;

public class NoteInputDto
{
    // int? : sans patId dans le JSON, la valeur reste null et [Required] le voit (un int vaudrait 0).
    [Required]
    [Range(1, int.MaxValue)]
    public int? PatId { get; set; }

    [Required]
    public string? Texte { get; set; }
}