using MediLabo.Notes.Domain;
using Microsoft.EntityFrameworkCore;

namespace MediLabo.Notes.Data;

public static class NotesSeed
{
    // Textes recopiés à l'identique du fichier fourni, espace en tête de la 8e note compris.
    private static Note[] NotesDeTest() =>
    [
        new Note { PatId = 1, Texte = "Le patient déclare qu'il 'se sent très bien' Poids égal ou inférieur au poids recommandé" },
        new Note { PatId = 2, Texte = "Le patient déclare qu'il ressent beaucoup de stress au travail Il se plaint également que son audition est anormale dernièrement" },
        new Note { PatId = 2, Texte = "Le patient déclare avoir fait une réaction aux médicaments au cours des 3 derniers mois Il remarque également que son audition continue d'être anormale" },
        new Note { PatId = 3, Texte = "Le patient déclare qu'il fume depuis peu" },
        new Note { PatId = 3, Texte = "Le patient déclare qu'il est fumeur et qu'il a cessé de fumer l'année dernière Il se plaint également de crises d’apnée respiratoire anormales Tests de laboratoire indiquant un taux de cholestérol LDL élevé" },
        new Note { PatId = 4, Texte = "Le patient déclare qu'il lui est devenu difficile de monter les escaliers Il se plaint également d’être essoufflé Tests de laboratoire indiquant que les anticorps sont élevés Réaction aux médicaments" },
        new Note { PatId = 4, Texte = "Le patient déclare qu'il a mal au dos lorsqu'il reste assis pendant longtemps" },
        new Note { PatId = 4, Texte = " Le patient déclare avoir commencé à fumer depuis peu Hémoglobine A1C supérieure au niveau recommandé" },
        new Note { PatId = 4, Texte = "Taille, Poids, Cholestérol, Vertige et Réaction" },
    ];

    public static async Task SeedAsync(NotesDbContext context)
    {
        if (await context.Notes.AnyAsync()) return;

        // Un serveur MongoDB seul refuse les transactions, que le fournisseur ouvre dès 2 documents :
        // on s'en passe ici, les 9 notes ne sont donc pas enregistrées en tout ou rien.
        context.Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
        context.Notes.AddRange(NotesDeTest());
        await context.SaveChangesAsync();
    }
}