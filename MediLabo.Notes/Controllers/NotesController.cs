using System.ComponentModel.DataAnnotations;
using MediLabo.Notes.Domain;
using MediLabo.Notes.Models;
using MediLabo.Notes.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MediLabo.Notes.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NotesController(NoteRepository repository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<NoteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByPatId([FromQuery, Required, Range(1, int.MaxValue)] int? patId)
    {
        // [ApiController] a déjà répondu 400 si patId est absent ou invalide : il a une valeur ici.
        List<Note> notes = await repository.FindByPatIdAsync(patId!.Value);
        return Ok(notes.Select(ToDto).ToList());
    }

    [HttpPost]
    [ProducesResponseType(typeof(NoteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] NoteInputDto dto)
    {
        Note note = new Note
        {
            PatId = dto.PatId!.Value,
            Texte = dto.Texte!
        };

        Note created = await repository.AddAsync(note);

        // CreatedAtAction ajoute l'en-tête Location : l'historique du patient, car aucun GET ne lit une note seule.
        return CreatedAtAction(nameof(GetByPatId), new { patId = created.PatId }, ToDto(created));
    }

    private static NoteDto ToDto(Note note)
    {
        return new NoteDto
        {
            Id = note.Id,
            PatId = note.PatId,
            Texte = note.Texte
        };
    }
}