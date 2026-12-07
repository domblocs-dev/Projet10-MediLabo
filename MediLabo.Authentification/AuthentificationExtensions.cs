using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MediLabo.Authentification;

public static class AuthentificationExtensions
{
    // Comptes en mémoire, Identity et contrôle HTTP basique, branchés de la même façon dans chaque service.
    public static IServiceCollection AddAuthentificationBasic(this IServiceCollection services)
    {
        services.AddDbContext<UtilisateursDbContext>(options =>
            options.UseInMemoryDatabase("Utilisateurs"));

        services.AddIdentityCore<IdentityUser>()
            .AddEntityFrameworkStores<UtilisateursDbContext>();

        services.AddAuthentication(BasicAuthenticationHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>(BasicAuthenticationHandler.SchemeName, null);

        return services;
    }
}