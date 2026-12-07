using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediLabo.Authentification;

public static class UtilisateursSeed
{
    // Crée les comptes de la section "Utilisateurs" (nom : mot de passe) de la configuration.
    // UserManager hache chaque mot de passe : la base en mémoire ne garde que le hachage.
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        List<IConfigurationSection> comptes = configuration.GetSection("Utilisateurs").GetChildren().ToList();
        if (comptes.Count == 0)
        {
            throw new InvalidOperationException("Aucun compte dans la section 'Utilisateurs' de la configuration.");
        }

        using IServiceScope scope = services.CreateScope();
        UserManager<IdentityUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (IConfigurationSection compte in comptes)
        {
            IdentityResult resultat = await userManager.CreateAsync(new IdentityUser(compte.Key), compte.Value ?? "");
            if (!resultat.Succeeded)
            {
                string erreurs = string.Join(" ", resultat.Errors.Select(erreur => erreur.Description));
                throw new InvalidOperationException($"Compte '{compte.Key}' refusé : {erreurs}");
            }
        }
    }
}