using MediLabo.Notes.Data;
using MediLabo.Notes.Domain;
using Microsoft.EntityFrameworkCore;

namespace MediLabo.Notes.Repositories;

public class NoteRepository(NotesDbContext context)
{
    public async Task<List<Note>> FindByPatIdAsync(int patId)
    {
        // L'ObjectId commence par l'instant de création : trier par Id donne l'ordre d'ajout.
        return await context.Notes
            .Where(n => n.PatId == patId)
            .OrderBy(n => n.Id)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Note> AddAsync(Note note)
    {
        context.Notes.Add(note);
        await context.SaveChangesAsync();
        return note;
    }
}