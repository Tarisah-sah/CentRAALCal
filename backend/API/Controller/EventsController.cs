using API.DTOs;
using Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace API.Controller;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    public async Task<ActionResult<List<EventDto>>> GetAll()
    {
        var events = await _eventService.GetAllEventsAsync();

        var dtos = events.Select(e => new EventDto
        {
            EventId = e.EventId,
            Titre = e.Titre,
            Lieu = e.Lieu,
            EventDate = e.EventDate,
            Note = e.Note,
            Organisateur = $"{e.Utilisateur.Prenom} {e.Utilisateur.Nom}",
            Participants = e.EventParticipants
                .Select(ep => $"{ep.Utilisateur.Prenom} {ep.Utilisateur.Nom}")
                .ToList()
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EventDto>> GetById(int id)
    {
        var e = await _eventService.GetEventByIdAsync(id);
        if (e == null) return NotFound();

        var dto = new EventDto
        {
            EventId = e.EventId,
            Titre = e.Titre,
            Lieu = e.Lieu,
            EventDate = e.EventDate,
            Note = e.Note,
            Organisateur = $"{e.Utilisateur.Prenom} {e.Utilisateur.Nom}",
            Participants = e.EventParticipants
                .Select(ep => $"{ep.Utilisateur.Prenom} {ep.Utilisateur.Nom}")
                .ToList()
        };

        return Ok(dto);
    }
}