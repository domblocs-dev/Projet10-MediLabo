using System.ComponentModel.DataAnnotations;

namespace MediLabo.Front.Models;

public class NoteInputDto
{
    // Pas un champ du formulaire : la page y met l'Id du patient affiché juste avant l'envoi.
    public int PatId { get; set; }

    [Required(ErrorMessage = "Le texte de la note est obligatoire.")]
    public string? Texte { get; set; }
}