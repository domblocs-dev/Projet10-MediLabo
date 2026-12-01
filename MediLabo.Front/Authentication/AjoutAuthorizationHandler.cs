using System.Net.Http.Headers;

namespace MediLabo.Front.Authentication;

// Ajoute l'en-tête Basic de la personne connectée à chaque appel vers la gateway.
// IHttpContextAccessor, car IHttpClientFactory crée ce gestionnaire en dehors de la requête en cours.
public class AjoutAuthorizationHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string? compte = httpContextAccessor.HttpContext?.User.FindFirst(CompteBasic.TypeRevendication)?.Value;

        if (request.Headers.Authorization is null && compte is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", compte);
        }

        return base.SendAsync(request, cancellationToken);
    }
}