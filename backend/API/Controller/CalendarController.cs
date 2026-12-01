using API.DTOs;
using Application.Service;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace API.Controller;

[ApiController]
[Route("api/[controller]")]
public class CalendarController : ControllerBase
{
    private readonly ICalendrierService _calendrierService;
    private readonly IEventService _eventService;
    private readonly IEntreeService _entreeService;
    private readonly IRendezVousService _rdvService;
    private readonly ITacheService _tacheService;

    public CalendarController(
        ICalendrierService calendrierService,
        IEventService eventService,
        IEntreeService entreeService,
        IRendezVousService rdvService,
        ITacheService tacheService)
    {
        _calendrierService = calendrierService;
        _eventService = eventService;
        _entreeService = entreeService;
        _rdvService = rdvService;
        _tacheService = tacheService;
    }

    // On choisit "qui on est" avec le sélecteur de profil
    // et le code envoie son identifiant. Les droits sont calculés ici à partir de l'organigramme.
    [HttpGet]
    public async Task<ActionResult<List<CalendarDto>>> GetCalendarFeed([FromQuery] int currentUserId)
    {
        var calendrier = await _calendrierService.GetCalendrierAsync(currentUserId);
        if (calendrier == null) return NotFound($"Utilisateur {currentUserId} introuvable.");

        var items = new List<CalendarDto>();

        // 1. ÉVÉNEMENTS : visibles par tout le club
        items.AddRange(calendrier.Evenements.Select(e => new CalendarDto
        {
            Id = $"event-{e.EventId}",
            Title = e.Titre,
            Start = e.EventDate,
            End = e.EventDate.AddHours(2),
            Category = "Event",
            SubType = "Événement Club",
            Description = e.Note,
            Location = e.Lieu,
            OwnerName = NomComplet(e.Utilisateur, "Club"),
            PeutModifier = calendrier.ADroitDeRegard(e.UserId),
            ProprietaireId = e.UserId,
            ParticipantIds = e.EventParticipants.Select(p => p.UserId).ToList(),
            Participants = e.EventParticipants
                .Where(p => p.Utilisateur != null)
                .Select(p => NomComplet(p.Utilisateur, ""))
                .ToList(),
            LinkedItems = e.Publications
                .Select(pub => $"Publication #{pub.PostId} : {pub.Legende}")
                .ToList()
        }));

        // 2. ABSENCES (Congés, Maladies, Télétravail) : motif masqué hors de mon périmètre
        items.AddRange(calendrier.Absences.Select(a =>
        {
            var type = a.MotifVisible ? a.Entree.TypeEntree : "Indisponible";
            return new CalendarDto
            {
                Id = $"entree-{a.Entree.EntryId}",
                Title = $"{type} - {NomComplet(a.Entree.Utilisateur, "")}",
                Start = a.Entree.DateDebut,
                End = a.Entree.DateFin,
                Category = "Entree",
                SubType = type,
                OwnerName = NomComplet(a.Entree.Utilisateur, "Utilisateur"),
                PeutModifier = calendrier.ADroitDeRegard(a.Entree.UserId),
                ProprietaireId = a.Entree.UserId
            };
        }));

        // 3. RENDEZ-VOUS
        items.AddRange(calendrier.Rdvs.Select(r => new CalendarDto
        {
            Id = $"rdv-{r.RdvId}",
            Title = r.Titre,
            Start = r.RdvDate,
            End = r.RdvDate.AddHours(1),
            Category = "RendezVous",
            SubType = "Rendez-vous",
            Description = r.Note,
            Location = r.Lieu,
            OwnerName = NomComplet(r.Utilisateur, "Organisateur"),
            PeutModifier = calendrier.ADroitDeRegard(r.UserId),
            ProprietaireId = r.UserId,
            ParticipantIds = r.RdvParticipants.Select(p => p.UserId).ToList(),
            TacheIdsLiees = r.RdvTaches.Select(rt => rt.TacheId).ToList(),
            Participants = r.RdvParticipants
                .Where(p => p.Utilisateur != null)
                .Select(p => NomComplet(p.Utilisateur, ""))
                .ToList(),
            LinkedItems = r.RdvTaches
                .Where(rt => rt.Tache != null)
                .Select(rt => $"Tâche : {rt.Tache.Titre} ({rt.Tache.Status})")
                .ToList()
        }));

        // 4. TÂCHES
        items.AddRange(calendrier.Taches.Select(t => new CalendarDto
        {
            Id = $"tache-{t.TacheId}",
            Title = $"[Tâche] {t.Titre}",
            Start = t.Echeance.AddHours(-1),
            End = t.Echeance,
            Category = "Tache",
            SubType = t.Status,
            Description = t.Notes,
            OwnerName = NomComplet(t.Responsable, "Porteur"),
            PeutModifier = calendrier.ADroitDeRegard(t.ResponsableId),
            ProprietaireId = t.ResponsableId,
            ParticipantIds = t.TacheParticipants.Select(p => p.UserId).ToList(),
            ProjetId = t.ProjetId,
            Commentaires = t.Commentaires
                .OrderBy(c => c.DateCreation)
                .Select(c => new CommentaireDto
                {
                    CommentaireId = c.CommentaireId,
                    Auteur = NomComplet(c.Utilisateur, "?"),
                    Contenu = c.Contenu,
                    DateCreation = c.DateCreation
                })
                .ToList(),
            Participants = t.TacheParticipants
                .Where(p => p.Utilisateur != null)
                .Select(p => NomComplet(p.Utilisateur, ""))
                .ToList(),
            LinkedItems = (t.Projet != null ? new List<string> { $"Projet : {t.Projet.NomProjet}" } : new())
                .Concat(t.RdvTaches
                    .Where(rt => rt.RendezVous != null)
                    .Select(rt => $"Rendez-vous : {rt.RendezVous.Titre} ({rt.RendezVous.RdvDate:dd/MM HH:mm})"))
                .ToList()
        }));

        return Ok(items);
    }

    private static string NomComplet(Utilisateur? u, string parDefaut) =>
        u != null ? $"{u.Prenom} {u.Nom}" : parDefaut;

    [HttpPost("entree")]
    public async Task<IActionResult> CreateEntree([FromBody] CreateEntreeDto dto)
    {
        if (dto.DateFin < dto.DateDebut)
            return BadRequest("La date de fin doit être postérieure à la date de début.");

        var entree = new Entree
        {
            DateDebut = dto.DateDebut,
            DateFin = dto.DateFin,
            TypeEntree = dto.TypeEntree,
            UserId = dto.UserId
        };

        var created = await _entreeService.CreateAsync(entree);
        return Ok(new { message = "Entrée créée", id = created.EntryId });
    }

    [HttpPost("rdv")]
    public async Task<IActionResult> CreateRendezVous([FromBody] CreateRendezVousDto dto)
    {
        var rdv = new RendezVous
        {
            Titre = dto.Titre,
            Lieu = dto.Lieu,
            RdvDate = dto.RdvDate,
            Note = dto.Note,
            UserId = dto.UserId,
            RdvParticipants = dto.ParticipantIds.Distinct()
                .Select(uid => new RdvParticipant { UserId = uid })
                .ToList(),
            RdvTaches = dto.TacheIds.Distinct()
                .Select(tid => new RdvTache { TacheId = tid })
                .ToList()
        };

        var created = await _rdvService.CreateAsync(rdv);
        return Ok(new { message = "Rendez-vous créé", id = created.RdvId });
    }

    // Règle (à valider avec le club) : on peut se confier une tâche à soi-même,
    // ou la confier à une personne sous soi dans l'organigramme.
    [HttpPost("tache")]
    public async Task<IActionResult> CreateTache([FromQuery] int currentUserId, [FromBody] CreateTacheDto dto)
    {
        if (!await _calendrierService.PeutConfierTacheAsync(currentUserId, dto.ResponsableId))
            return StatusCode(StatusCodes.Status403Forbidden,
                "Vous pouvez vous confier une tâche, ou en confier une aux personnes sous vous dans l'organigramme.");

        var tache = new Tache
        {
            Titre = dto.Titre,
            ResponsableId = dto.ResponsableId,
            Echeance = dto.Echeance,
            Status = dto.Status,
            Notes = dto.Notes,
            ProjetId = dto.ProjetId,
            DateCreation = DateTime.Now,
            TacheParticipants = dto.ParticipantIds
                .Append(dto.ResponsableId) // le porteur fait toujours partie des participants
                .Distinct()
                .Select(uid => new TacheParticipant { UserId = uid })
                .ToList()
        };

        var created = await _tacheService.CreateAsync(tache);
        return Ok(new { message = "Tâche créée", id = created.TacheId });
    }

    [HttpPost("event")]
    public async Task<IActionResult> CreateEvent([FromBody] CreateEventDto dto)
    {
        var newEvent = new Event
        {
            Titre = dto.Titre,
            Lieu = dto.Lieu,
            EventDate = dto.EventDate,
            Note = dto.Note,
            UserId = dto.UserId,
            EventParticipants = dto.ParticipantIds.Distinct()
                .Select(uid => new EventParticipant { UserId = uid })
                .ToList()
        };

        // Si l'utilisateur coche "Publier sur le portail", EF Core crée automatiquement la publication liée !
        if (dto.PublierSurPortail)
        {
            newEvent.Publications.Add(new Publication
            {
                CreateurId = dto.UserId,
                Legende = $"Nouvel événement : {dto.Titre} le {dto.EventDate:dd/MM/yyyy à HH:mm} ({dto.Lieu})",
                DateCreation = DateTime.Now
            });
        }

        var created = await _eventService.CreateAsync(newEvent);
        return Ok(new { message = "Événement créé", id = created.EventId });
    }

    // =====================================================================
    //  MODIFICATION / SUPPRESSION
    //  currentUserId = profil choisi dans "Voir en tant que" (pas de connexion dans la maquette).
    //  Règle : le propriétaire de l'élément, ou quelqu'un au-dessus de lui dans l'organigramme.
    // =====================================================================

    private const string RefusDroits =
        "Vous ne pouvez modifier que vos éléments ou ceux des personnes sous vous dans l'organigramme.";

    [HttpPut("entree/{id:int}")]
    public async Task<IActionResult> UpdateEntree(int id, [FromQuery] int currentUserId, [FromBody] UpdateEntreeDto dto)
    {
        if (dto.DateFin < dto.DateDebut)
            return BadRequest("La date de fin doit être postérieure à la date de début.");

        var entree = await _entreeService.GetByIdAsync(id);
        if (entree == null) return NotFound();
        if (!await _calendrierService.PeutModifierAsync(currentUserId, entree.UserId))
            return StatusCode(StatusCodes.Status403Forbidden, RefusDroits);

        entree.DateDebut = dto.DateDebut;
        entree.DateFin = dto.DateFin;
        entree.TypeEntree = dto.TypeEntree;
        await _entreeService.UpdateAsync(entree);
        return NoContent();
    }

    [HttpDelete("entree/{id:int}")]
    public async Task<IActionResult> DeleteEntree(int id, [FromQuery] int currentUserId)
    {
        var entree = await _entreeService.GetByIdAsync(id);
        if (entree == null) return NotFound();
        if (!await _calendrierService.PeutModifierAsync(currentUserId, entree.UserId))
            return StatusCode(StatusCodes.Status403Forbidden, RefusDroits);

        await _entreeService.DeleteAsync(entree);
        return NoContent();
    }

    [HttpPut("rdv/{id:int}")]
    public async Task<IActionResult> UpdateRendezVous(int id, [FromQuery] int currentUserId, [FromBody] UpdateRendezVousDto dto)
    {
        var rdv = await _rdvService.GetByIdAsync(id);
        if (rdv == null) return NotFound();
        if (!await _calendrierService.PeutModifierAsync(currentUserId, rdv.UserId))
            return StatusCode(StatusCodes.Status403Forbidden, RefusDroits);

        rdv.Titre = dto.Titre;
        rdv.Lieu = dto.Lieu;
        rdv.RdvDate = dto.RdvDate;
        rdv.Note = dto.Note;

        // Remplace les tâches reliées
        var tacheIds = dto.TacheIds.Distinct().ToHashSet();
        foreach (var rt in rdv.RdvTaches.Where(rt => !tacheIds.Contains(rt.TacheId)).ToList())
            rdv.RdvTaches.Remove(rt);
        foreach (var tid in tacheIds.Where(tid => rdv.RdvTaches.All(rt => rt.TacheId != tid)))
            rdv.RdvTaches.Add(new RdvTache { RdvId = rdv.RdvId, TacheId = tid });

        await _rdvService.UpdateAsync(rdv);
        return NoContent();
    }

    [HttpDelete("rdv/{id:int}")]
    public async Task<IActionResult> DeleteRendezVous(int id, [FromQuery] int currentUserId)
    {
        var rdv = await _rdvService.GetByIdAsync(id);
        if (rdv == null) return NotFound();
        if (!await _calendrierService.PeutModifierAsync(currentUserId, rdv.UserId))
            return StatusCode(StatusCodes.Status403Forbidden, RefusDroits);

        await _rdvService.DeleteAsync(rdv); // participants et liens aux tâches supprimés en cascade
        return NoContent();
    }

    [HttpPut("tache/{id:int}")]
    public async Task<IActionResult> UpdateTache(int id, [FromQuery] int currentUserId, [FromBody] UpdateTacheDto dto)
    {
        var tache = await _tacheService.GetByIdAsync(id);
        if (tache == null) return NotFound();
        if (!await _calendrierService.PeutModifierAsync(currentUserId, tache.ResponsableId))
            return StatusCode(StatusCodes.Status403Forbidden, RefusDroits);

        // Confier la tâche à quelqu'un d'autre : même règle qu'à la création
        if (dto.ResponsableId != tache.ResponsableId &&
            !await _calendrierService.PeutConfierTacheAsync(currentUserId, dto.ResponsableId))
            return StatusCode(StatusCodes.Status403Forbidden,
                "Vous ne pouvez confier une tâche qu'à vous-même ou aux personnes sous vous dans l'organigramme.");

        tache.Titre = dto.Titre;
        tache.Echeance = dto.Echeance;
        tache.Status = dto.Status;
        tache.Notes = dto.Notes;
        tache.ResponsableId = dto.ResponsableId;
        tache.ProjetId = dto.ProjetId;

        // Remplace la liste des participants (le porteur en fait toujours partie)
        var nouveaux = dto.ParticipantIds.Append(dto.ResponsableId).Distinct().ToHashSet();
        foreach (var p in tache.TacheParticipants.Where(p => !nouveaux.Contains(p.UserId)).ToList())
            tache.TacheParticipants.Remove(p);
        foreach (var uid in nouveaux.Where(uid => tache.TacheParticipants.All(p => p.UserId != uid)))
            tache.TacheParticipants.Add(new TacheParticipant { TacheId = tache.TacheId, UserId = uid });

        await _tacheService.UpdateAsync(tache);
        return NoContent();
    }

    // Fil de commentaires : toute personne qui voit la tâche peut commenter
    [HttpPost("tache/{id:int}/commentaires")]
    public async Task<IActionResult> AddCommentaireTache(int id, [FromQuery] int currentUserId, [FromBody] CreateCommentaireDto dto)
    {
        var tache = await _tacheService.GetByIdAsync(id);
        if (tache == null) return NotFound();
        if (!await _calendrierService.PeutVoirTacheAsync(currentUserId, tache))
            return StatusCode(StatusCodes.Status403Forbidden, "Vous ne voyez pas cette tâche.");

        var commentaire = await _tacheService.AjouterCommentaireAsync(new TacheCommentaire
        {
            TacheId = id,
            UserId = currentUserId,
            Contenu = dto.Contenu.Trim()
        });
        return Ok(new { id = commentaire.CommentaireId });
    }

    [HttpDelete("tache/{id:int}")]
    public async Task<IActionResult> DeleteTache(int id, [FromQuery] int currentUserId)
    {
        var tache = await _tacheService.GetByIdAsync(id);
        if (tache == null) return NotFound();
        if (!await _calendrierService.PeutModifierAsync(currentUserId, tache.ResponsableId))
            return StatusCode(StatusCodes.Status403Forbidden, RefusDroits);

        await _tacheService.DeleteAsync(tache); // participants et liens aux RDV supprimés en cascade
        return NoContent();
    }

    [HttpPut("event/{id:int}")]
    public async Task<IActionResult> UpdateEvent(int id, [FromQuery] int currentUserId, [FromBody] UpdateEventDto dto)
    {
        var ev = await _eventService.GetEventByIdAsync(id);
        if (ev == null) return NotFound();
        if (!await _calendrierService.PeutModifierAsync(currentUserId, ev.UserId))
            return StatusCode(StatusCodes.Status403Forbidden, RefusDroits);

        ev.Titre = dto.Titre;
        ev.Lieu = dto.Lieu;
        ev.EventDate = dto.EventDate;
        ev.Note = dto.Note;
        await _eventService.UpdateAsync(ev);
        return NoContent();
    }

    [HttpDelete("event/{id:int}")]
    public async Task<IActionResult> DeleteEvent(int id, [FromQuery] int currentUserId)
    {
        var ev = await _eventService.GetEventByIdAsync(id);
        if (ev == null) return NotFound();
        if (!await _calendrierService.PeutModifierAsync(currentUserId, ev.UserId))
            return StatusCode(StatusCodes.Status403Forbidden, RefusDroits);

        await _eventService.DeleteAsync(ev); // participants supprimés, publications détachées (EventId = NULL)
        return NoContent();
    }
}
