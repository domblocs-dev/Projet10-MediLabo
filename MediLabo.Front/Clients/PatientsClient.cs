using System.Net;
using System.Net.Http.Headers;
using MediLabo.Front.Models;

namespace MediLabo.Front.Clients;

public class PatientsClient(HttpClient httpClient)
{
    // Vérifie un compte auprès du service Patients : 200, le couple est bon ; 401, il est refusé.
    // L'en-tête est posé ici, car la personne n'est pas encore connectée.
    public async Task<bool> VerifierCompteAsync(string compte)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, "api/patients");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", compte);
        using HttpResponseMessage response = await httpClient.SendAsync(request);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<List<PatientDto>> GetAllAsync()
    {
        return await httpClient.GetFromJsonAsync<List<PatientDto>>("api/patients") ?? [];
    }

    // Patient absent (404) : on rend null, et la page affichera un message,
    // au lieu de l'erreur 500 que donnerait GetFromJsonAsync (exception sur le 404).
    // Les autres erreurs (500, 502) restent des exceptions : une panne
    // ne doit pas passer pour un patient absent.

    public async Task<PatientDto?> GetByIdAsync(int id)
    {
        using HttpResponseMessage response = await httpClient.GetAsync($"api/patients/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PatientDto>();
    }

    // Données refusées par le service (400) : on rend null, et la page affichera un message.
    // Les autres erreurs (500, 502) restent des exceptions, comme pour GetByIdAsync.
    public async Task<PatientDto?> CreateAsync(PatientInputDto patient)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/patients", patient);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PatientDto>();
    }

    // Modification faite (204) : true. Patient absent (404) ou données refusées (400) : false,
    // et la page affichera un message. Les pannes (500, 502) restent des exceptions.
    public async Task<bool> UpdateAsync(int id, PatientInputDto patient)
    {
        using HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/patients/{id}", patient);

        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
}
