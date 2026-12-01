using Domain;
using Infrastructure.EF;

namespace Application.Service;

public class HoraireService : IHoraireService
{
    private readonly IHoraireRepository _horaireRepository;
    private readonly IUtilisateurRepository _utilisateurRepository;
    private readonly IOrganigrammeService _organigrammeService;

    public HoraireService(
        IHoraireRepository horaireRepository,
        IUtilisateurRepository utilisateurRepository,
        IOrganigrammeService organigrammeService)
    {
        _horaireRepository = horaireRepository;
        _utilisateurRepository = utilisateurRepository;
        _organigrammeService = organigrammeService;
    }

    public async Task<List<(Utilisateur Utilisateur, List<Horaire> Plages)>> GetHorairesVisiblesAsync(int currentUserId)
    {
        var perimetre = await _organigrammeService.GetPerimetreAsync(currentUserId);
        var ids = perimetre.Append(currentUserId).ToHashSet();

        var utilisateurs = (await _utilisateurRepository.GetAllAsync())
            .Where(u => ids.Contains(u.UserId))
            .OrderBy(u => u.UserId == currentUserId ? 0 : 1) // moi en premier
            .ThenBy(u => u.Nom)
            .ToList();
        var horaires = await _horaireRepository.GetByUtilisateursAsync(ids);

        return utilisateurs
            .Select(u => (u, horaires.Where(h => h.UserId == u.UserId).ToList()))
            .ToList();
    }
}