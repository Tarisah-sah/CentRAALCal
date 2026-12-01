using Domain;
using Infrastructure.EF;

namespace Application.Service;

public class UtilisateurService : IUtilisateurService
{
    private readonly IUtilisateurRepository _utilisateurRepository;

    public UtilisateurService(IUtilisateurRepository utilisateurRepository)
    {
        _utilisateurRepository = utilisateurRepository;
    }

    public async Task<List<Utilisateur>> GetAllAsync() => await _utilisateurRepository.GetAllAsync();

    public async Task<Utilisateur?> GetByIdAsync(int id) => await _utilisateurRepository.GetByIdAsync(id);
}