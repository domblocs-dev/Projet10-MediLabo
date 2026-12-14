using System.Globalization;
using MediLabo.Risque.Models;

namespace MediLabo.Risque.Services;

public static class EvaluateurRisque
{
    // Les 11 termes déclencheurs du client. Un terme compte une fois s'il apparaît sous l'une de ses
    // formes ; une forme courte suffit quand les variantes la contiennent (« Vertige » trouve « vertiges »).
    private static readonly string[][] Termes =
    [
        ["Hémoglobine A1C"],
        ["Microalbumine"],
        ["Taille"],
        ["Poids"],
        ["Fumeur", "Fumeuse"],
        ["Anormal", "Anormaux"],
        ["Cholestérol"],
        ["Vertige"],
        ["Rechute"],
        ["Réaction"],
        ["Anticorps"],
    ];

    public static NiveauRisque Evaluer(DateOnly dateNaissance, string genre,
    IEnumerable<string> textesNotes, DateOnly aujourdhui)
    {
        if (genre is not ("F" or "M"))
        {
            throw new ArgumentException($"Genre inconnu : {genre}.", nameof(genre));
        }
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dateNaissance, aujourdhui);

        int age = CalculerAge(dateNaissance, aujourdhui);
        int declencheurs = CompterDeclencheurs(textesNotes);

        // Chaque nombre est un seuil « au moins », testé du plus grave au moins grave ; None par défaut.
        if (age >= 30)
        {
            return declencheurs switch
            {
                >= 8 => NiveauRisque.EarlyOnset,
                >= 6 => NiveauRisque.InDanger,
                >= 2 => NiveauRisque.Borderline,
                _ => NiveauRisque.None,
            };
        }
        if (genre == "M")
        {
            return declencheurs switch
            {
                >= 5 => NiveauRisque.EarlyOnset,
                >= 3 => NiveauRisque.InDanger,
                _ => NiveauRisque.None,
            };
        }
        return declencheurs switch
        {
            >= 7 => NiveauRisque.EarlyOnset,
            >= 4 => NiveauRisque.InDanger,
            _ => NiveauRisque.None,
        };
    }

    private static int CalculerAge(DateOnly dateNaissance, DateOnly aujourdhui)
    {
        int age = aujourdhui.Year - dateNaissance.Year;
        // Anniversaire pas encore passé cette année : une année de moins (âge révolu).
        if (dateNaissance.AddYears(age) > aujourdhui)
        {
            age--;
        }
        return age;
    }

    private static int CompterDeclencheurs(IEnumerable<string> textesNotes)
    {
        // Comparaison qui ignore la casse et les accents (« cholesterol » trouve « Cholestérol »).
        CompareInfo comparaison = CultureInfo.InvariantCulture.CompareInfo;
        CompareOptions options = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

        return Termes.Count(formes =>
            formes.Any(forme =>
                textesNotes.Any(texte => comparaison.IndexOf(texte, forme, options) >= 0)));
    }
}