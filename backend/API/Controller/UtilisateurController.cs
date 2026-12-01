using API.DTOs;
using Application.Service;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace API.Controller;

[ApiController]
[Route("api/[controller]")]
public class UtilisateursController : ControllerBase
{
    private readonly IUtilisateurService _utilisateurService;
    private readonly IOrganigrammeService _organigrammeService;

    public UtilisateursController(IUtilisateurService utilisateurService, IOrganigrammeService organigrammeService)
    {
        _utilisateurService = utilisateurService;
        _organigrammeService = organigrammeService;
    }

    // Liste des profils fictifs pour le sélecteur "Voir en tant que"
    [HttpGet]
    public async Task<ActionResult<List<UtilisateurDto>>> GetAll()
    {
        var utilisateurs = await _utilisateurService.GetAllAsync();
        var perimetres = await _organigrammeService.GetTousLesPerimetresAsync();

        return Ok(utilisateurs
            .Select(u => ToDto(u, perimetres.GetValueOrDefault(u.UserId)?.Count ?? 0))
            .ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UtilisateurDto>> GetById(int id)
    {
        var u = await _utilisateurService.GetByIdAsync(id);
        if (u == null) return NotFound();

        var perimetre = await _organigrammeService.GetPerimetreAsync(id);
        return Ok(ToDto(u, perimetre.Count));
    }

    private static UtilisateurDto ToDto(Utilisateur u, int nbSousResponsabilite) => new()
    {
        UserId = u.UserId,
        Nom = u.Nom,
        Prenom = u.Prenom,
        Email = u.Email,
        Fonction = u.Fonction,
        ServiceId = u.ServiceId,
        ServiceNom = u.Service.ServiceNom,
        ManagerId = u.ManagerId,
        ManagerNom = u.Manager != null ? $"{u.Manager.Prenom} {u.Manager.Nom}" : null,
        NbPersonnesSousResponsabilite = nbSousResponsabilite
    };
}