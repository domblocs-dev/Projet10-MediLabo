using System.Text.Json.Serialization;

namespace MediLabo.Front.Models;

// Copie de l'enum du service Risque : la lecture refuse tout niveau inconnu (page d'erreur).
// Risque envoie le niveau en texte (« InDanger ») : sans ce convertisseur, la lecture échouerait.
[JsonConverter(typeof(JsonStringEnumConverter<NiveauRisque>))]
public enum NiveauRisque
{
    None,
    Borderline,
    InDanger,
    EarlyOnset
}