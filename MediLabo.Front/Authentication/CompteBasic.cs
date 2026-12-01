using System.Text;

namespace MediLabo.Front.Authentication;

// Le format de l'en-tête Basic, écrit à un seul endroit : la page de connexion le fabrique,
// le cookie le garde, AjoutAuthorizationHandler le renvoie à chaque appel.
public static class CompteBasic
{
    public const string TypeRevendication = "medilabo:basic";

    public static string Encoder(string nom, string motDePasse) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes($"{nom}:{motDePasse}"));
}