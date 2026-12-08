using System.Net;
using MediLabo.Front.Models;

namespace MediLabo.Front.Clients;

public class NotesClient(HttpClient httpClient)
{
    public async Task<List<NoteDto>> GetByPatIdAsync(int patId)
    {
        return await httpClient.GetFromJsonAsync<List<NoteDto>>($"api/notes?patId={patId}") ?? [];
    }

    // Note enregistrée (201) : true. Données refusées (400) : false, et la page affichera un message.
    // Les autres erreurs (401, 500, 502) restent des exceptions, comme pour la lecture.
    public async Task<bool> CreateAsync(NoteInputDto note)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/notes", note);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
}