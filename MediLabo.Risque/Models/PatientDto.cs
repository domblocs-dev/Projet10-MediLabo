namespace MediLabo.Risque.Models;

// Seuls les champs utiles au calcul : Risque n'a besoin ni du nom, ni de l'adresse, ni du téléphone.
public class PatientDto
{
    public required DateOnly DateNaissance { get; set; }
    public required string Genre { get; set; }
}