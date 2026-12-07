using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MediLabo.Authentification;

// ASP.NET Core ne fournit pas l'authentification HTTP basique : ce gestionnaire lit l'en-tête
// Authorization et fait vérifier le nom et le mot de passe par Identity.
public class BasicAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    UserManager<IdentityUser> userManager)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Basic";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out AuthenticationHeaderValue? entete)
            || !string.Equals(entete.Scheme, SchemeName, StringComparison.OrdinalIgnoreCase)
            || entete.Parameter is null)
        {
            return AuthenticateResult.NoResult();
        }

        string nomEtMotDePasse;
        try
        {
            nomEtMotDePasse = Encoding.UTF8.GetString(Convert.FromBase64String(entete.Parameter));
        }
        catch (FormatException)
        {
            return AuthenticateResult.Fail("En-tête Basic mal formé.");
        }

        int separateur = nomEtMotDePasse.IndexOf(':');
        if (separateur < 0)
        {
            return AuthenticateResult.Fail("En-tête Basic mal formé.");
        }

        string nom = nomEtMotDePasse[..separateur];
        string motDePasse = nomEtMotDePasse[(separateur + 1)..];

        IdentityUser? utilisateur = await userManager.FindByNameAsync(nom);
        if (utilisateur is null || !await userManager.CheckPasswordAsync(utilisateur, motDePasse))
        {
            return AuthenticateResult.Fail("Nom ou mot de passe incorrect.");
        }

        ClaimsIdentity identite = new([new Claim(ClaimTypes.Name, utilisateur.UserName!)], Scheme.Name);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identite), Scheme.Name));
    }

    // Le 401 indique la méthode attendue, comme le prévoit HTTP.
    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Basic realm=\"MediLabo\", charset=\"UTF-8\"";
        return base.HandleChallengeAsync(properties);
    }
}