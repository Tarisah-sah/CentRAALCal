using Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace API.Controller;

[ApiController]
[Route("api/[controller]")]
public class ProjetsController : ControllerBase
{
    private readonly IProjetService _projetService;
    public ProjetsController(IProjetService projetService) => _projetService = projetService;

    // Liste des projets pour regrouper les tâches (menu déroulant du formulaire)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projets = await _projetService.GetAllAsync();
        return Ok(projets.Select(p => new { p.ProjetId, p.NomProjet, p.Echeance }));
    }
}