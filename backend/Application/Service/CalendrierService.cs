using Domain;

namespace Application.Service;

/// <summary>
/// Règles de visibilité du calendrier, basées sur l'organigramme :
/// - mes propres éléments : tout, avec le motif ;
/// - les personnes sous moi dans l'organigramme (tous niveaux) : tout, avec le motif d'absence ;
/// - les autres : leurs absences apparaissent "Indisponible" (sauf télétravail), leurs rendez-vous
///   et tâches seulement si j'y participe ;
/// - les événements du club : visibles par tous.
/// </summary>
public class CalendrierService : ICalendrierService
{
    private readonly IUtilisateurService _utilisateurService;
    private readonly IOrganigrammeService _organigrammeService;
    private readonly IEventService _eventService;
    private readonly IEntreeService _entreeService;
    private readonly IRendezVousService _rdvService;
    private readonly ITacheService _tacheService;

    public CalendrierService(
        IUtilisateurService utilisateurService,
        IOrganigrammeService organigrammeService,
        IEventService eventService,
        IEntreeService entreeService,
        IRendezVousService rdvService,
        ITacheService tacheService)
    {
        _utilisateurService = utilisateurService;
        _organigrammeService = organigrammeService;
        _eventService = eventService;
        _entreeService = entreeService;
        _rdvService = rdvService;
        _tacheService = tacheService;
    }

    public async Task<CalendrierVisible?> GetCalendrierAsync(int currentUserId)
    {
        var utilisateur = await _utilisateurService.GetByIdAsync(currentUserId);
        if (utilisateur == null) return null;

        var perimetre = await _organigrammeService.GetPerimetreAsync(currentUserId);

        // "J'ai un droit de regard sur cette personne" = c'est moi, ou elle est sous moi dans l'organigramme
        bool aDroitDeRegard(int userId) => userId == currentUserId || perimetre.Contains(userId);

        var evenements = await _eventService.GetAllEventsAsync();

        var absences = (await _entreeService.GetAllAsync())
            .Select(e => new AbsenceVisible(e, aDroitDeRegard(e.UserId) || e.TypeEntree == "Télétravail"))
            .ToList();

        var rdvs = (await _rdvService.GetAllAsync())
            .Where(r => aDroitDeRegard(r.UserId) || r.RdvParticipants.Any(p => aDroitDeRegard(p.UserId)))
            .ToList();

        var taches = (await _tacheService.GetAllAsync())
            .Where(t => aDroitDeRegard(t.ResponsableId) || t.TacheParticipants.Any(p => aDroitDeRegard(p.UserId)))
            .ToList();

        return new CalendrierVisible(utilisateur, perimetre, evenements, absences, rdvs, taches);
    }

    public async Task<bool> PeutModifierAsync(int currentUserId, int proprietaireId)
    {
        if (currentUserId == proprietaireId) return true;
        var perimetre = await _organigrammeService.GetPerimetreAsync(currentUserId);
        return perimetre.Contains(proprietaireId);
    }

    // Même règle que la modification, mais nommée à part : c'est une décision métier
    // qui pourrait évoluer séparément (question à poser).
    public Task<bool> PeutConfierTacheAsync(int currentUserId, int porteurId) =>
        PeutModifierAsync(currentUserId, porteurId);

    public async Task<bool> PeutVoirTacheAsync(int currentUserId, Tache tache)
    {
        var perimetre = await _organigrammeService.GetPerimetreAsync(currentUserId);
        bool aDroitDeRegard(int userId) => userId == currentUserId || perimetre.Contains(userId);
        return aDroitDeRegard(tache.ResponsableId) || tache.TacheParticipants.Any(p => aDroitDeRegard(p.UserId));
    }
}
