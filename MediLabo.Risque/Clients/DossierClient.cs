using System.Net;
using System.Text.Json;
using MediLabo.Risque.Models;

namespace MediLabo.Risque.Clients;

public class DossierClient(IHttpClientFactory fabrique, ILogger<DossierClient> logger)
{
    public async Task<ReponseDossier> GetDossierAsync(int patId)
    {
        PatientDto patient;
        try
        {
            using HttpResponseMessage reponse = await fabrique.CreateClient("Patients").GetAsync($"api/patients/{patId}");

            if (reponse.StatusCode == HttpStatusCode.NotFound)
            {
                return new PatientInconnu(patId);
            }

            reponse.EnsureSuccessStatusCode();
            patient = await reponse.Content.ReadFromJsonAsync<PatientDto>()
                ?? throw new JsonException("Réponse vide.");
        }
        catch (Exception e) when (EstUnePanne(e))
        {
            logger.LogWarning(e, "Appel au service Patients en échec pour le patient {PatId}.", patId);
            return new ServiceEnErreur("Patients");
        }

        // Notes n'est appelé que si le patient existe.
        List<NoteDto> notes;
        try
        {
            notes = await fabrique.CreateClient("Notes").GetFromJsonAsync<List<NoteDto>>($"api/notes?patId={patId}")
                ?? throw new JsonException("Réponse vide.");
        }
        catch (Exception e) when (EstUnePanne(e))
        {
            logger.LogWarning(e, "Appel au service Notes en échec pour le patient {PatId}.", patId);
            return new ServiceEnErreur("Notes");
        }

        return new DossierTrouve(patient, notes);
    }

    // Le service appelé n'a pas donné de réponse utilisable. Toute autre exception est une erreur
    // de notre code : elle n'est pas attrapée, pour rester visible (500).
    private static bool EstUnePanne(Exception e) =>
        e is HttpRequestException or JsonException or TaskCanceledException;
}