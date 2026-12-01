using API.DTOs;
using Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace API.Controller;

[ApiController]
[Route("api/[controller]")]
public class HorairesController : ControllerBase
{
    private readonly IHoraireService _horaireService;
    public HorairesController(IHoraireService horaireService) => _horaireService = horaireService;

    // Horaires habituels de moi + des personnes sous moi dans l'organigramme
    [HttpGet]
    public async Task<ActionResult<List<HorairePersonneDto>>> Get([FromQuery] int currentUserId)
    {
        var horaires = await _horaireService.GetHorairesVisiblesAsync(currentUserId);

        return Ok(horaires.Select(h => new HorairePersonneDto
        {
            UserId = h.Utilisateur.UserId,
            NomComplet = $"{h.Utilisateur.Prenom} {h.Utilisateur.Nom}",
            Fonction = h.Utilisateur.Fonction,
            Plages = h.Plages.Select(p => new PlageHoraireDto
            {
                JourSemaine = p.JourSemaine,
                HeureDebut = p.HeureDebut.ToString(@"hh\:mm"),
                HeureFin = p.HeureFin.ToString(@"hh\:mm")
            }).ToList()
        }).ToList());
    }
}