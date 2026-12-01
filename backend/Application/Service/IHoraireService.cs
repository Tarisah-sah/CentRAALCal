using Domain;

namespace Application.Service;

public interface IHoraireService
{
    /// <summary>
    /// Horaires visibles par la personne courante : les siens et ceux des personnes sous elle
    /// dans l'organigramme (même règle de droit de regard que pour le calendrier).
    /// </summary>
    Task<List<(Utilisateur Utilisateur, List<Horaire> Plages)>> GetHorairesVisiblesAsync(int currentUserId);
}