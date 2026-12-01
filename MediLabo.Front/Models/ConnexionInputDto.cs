using System.ComponentModel.DataAnnotations;

namespace MediLabo.Front.Models;

public class ConnexionInputDto
{
    [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire.")]
    public string? Nom { get; set; }

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    public string? MotDePasse { get; set; }
}