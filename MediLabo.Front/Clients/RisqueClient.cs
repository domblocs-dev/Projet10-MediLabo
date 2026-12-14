using MediLabo.Front.Models;

namespace MediLabo.Front.Clients;

public class RisqueClient(HttpClient httpClient)
{
    // Une erreur (401, 404, 502) ou une réponse vide lève une exception, et la fiche affiche
    // une page d'erreur : une panne ne doit jamais passer pour un niveau, surtout pas « None ».
    public async Task<RisqueDto> GetByPatIdAsync(int patId)
    {
        return await httpClient.GetFromJsonAsync<RisqueDto>($"api/risques/{patId}")
            ?? throw new InvalidOperationException("Réponse vide du service Risque.");
    }
}