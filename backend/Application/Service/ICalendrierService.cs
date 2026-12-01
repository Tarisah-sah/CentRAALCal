using Domain;

namespace Application.Service;

/// <summary>Une absence telle que la personne courante a le droit de la voir.</summary>
/// <param name="MotifVisible">false : on affiche "Indisponible" au lieu du motif (Congé, Maladie...).</param>
public record AbsenceVisible(Entree Entree, bool MotifVisible);

/// <summary>Tout ce que la personne courante voit dans son calendrier, déjà filtré.</summary>
public record CalendrierVisible(
    Utilisateur Utilisateur,
    HashSet<int> Perimetre,
    List<Event> Evenements,
    List<AbsenceVisible> Absences,
    List<RendezVous> Rdvs,
    List<Tache> Taches)
{
    /// <summary>C'est moi, ou la personne est sous moi dans l'organigramme.</summary>
    public bool ADroitDeRegard(int userId) => userId == Utilisateur.UserId || Perimetre.Contains(userId);
}

public interface ICalendrierService
{
    /// <summary>Renvoie null si l'utilisateur n'existe pas.</summary>
    Task<CalendrierVisible?> GetCalendrierAsync(int currentUserId);

    /// <summary>
    /// Règle de modification / suppression : on peut modifier un élément dont on est le propriétaire
    /// (auteur de l'absence, organisateur, responsable de la tâche) ou dont le propriétaire est
    /// sous nous dans l'organigramme.
    /// </summary>
    Task<bool> PeutModifierAsync(int currentUserId, int proprietaireId);

    /// <summary>
    /// Règle de création d'une tâche : on peut se confier une tâche à soi-même,
    /// ou la confier à une personne sous nous dans l'organigramme.
    /// </summary>
    Task<bool> PeutConfierTacheAsync(int currentUserId, int porteurId);

    /// <summary>On voit (et on peut commenter) une tâche si on en est porteur ou participant,
    /// ou si le porteur ou un participant est sous nous dans l'organigramme.</summary>
    Task<bool> PeutVoirTacheAsync(int currentUserId, Tache tache);
}