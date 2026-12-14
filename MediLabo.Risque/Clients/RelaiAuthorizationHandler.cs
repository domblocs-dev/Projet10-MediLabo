using System.Net.Http.Headers;

namespace MediLabo.Risque.Clients;

// Recopie l'en-tête Authorization reçu par Risque dans ses appels à Patients et Notes :
// ces services contrôlent ainsi le compte de la personne qui a demandé le risque.
// IHttpContextAccessor, car IHttpClientFactory crée ce gestionnaire en dehors de la requête en cours.
public class RelaiAuthorizationHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string? enteteRecu = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

        if (request.Headers.Authorization is null
            && AuthenticationHeaderValue.TryParse(enteteRecu, out AuthenticationHeaderValue? entete))
        {
            request.Headers.Authorization = entete;
        }

        return base.SendAsync(request, cancellationToken);
    }
}