using MediLabo.Risque.Clients;
using MediLabo.Risque.Models;
using MediLabo.Risque.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediLabo.Risque.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RisquesController(DossierClient dossierClient) : ControllerBase
{
    [HttpGet("{patId:int}")]
    [ProducesResponseType(typeof(RisqueDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetByPatId(int patId)
    {
        ReponseDossier reponse = await dossierClient.GetDossierAsync(patId);

        return reponse switch
        {
            DossierTrouve dossier => Ok(new RisqueDto(patId, Evaluer(dossier))),
            PatientInconnu => NotFound(),
            ServiceEnErreur erreur => Problem(
                statusCode: StatusCodes.Status502BadGateway,
                detail: $"Le service {erreur.Service} n'a pas donné de réponse utilisable."),
            // Une union laissée à sa valeur par défaut ne contient rien : erreur de notre code (500).
            null => throw new InvalidOperationException("Réponse du dossier vide."),
        };
    }

    private static NiveauRisque Evaluer(DossierTrouve dossier) =>
        EvaluateurRisque.Evaluer(
            dossier.Patient.DateNaissance,
            dossier.Patient.Genre,
            dossier.Notes.Select(note => note.Texte),
            DateOnly.FromDateTime(DateTime.Now));
}