using System.Text.Json.Serialization;

namespace MediLabo.Risque.Models;

// Les noms reprennent ceux du client (fichier du sprint 3) : le niveau se compare mot pour mot.
// En JSON, le niveau s'écrit en texte (« InDanger », et non 2) : la réponse se lit sans connaître l'ordre de l'enum.
[JsonConverter(typeof(JsonStringEnumConverter<NiveauRisque>))]
public enum NiveauRisque
{
    None,
    Borderline,
    InDanger,
    EarlyOnset
}