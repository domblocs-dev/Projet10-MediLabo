using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediLabo.Authentification;

// IdentityUserContext ne contient que les utilisateurs : pas les rôles d'IdentityDbContext,
// puisque l'énoncé exclut la gestion des droits.
public class UtilisateursDbContext(DbContextOptions<UtilisateursDbContext> options)
    : IdentityUserContext<IdentityUser>(options);