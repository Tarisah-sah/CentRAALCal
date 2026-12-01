using Domain;
using Infrastructure.EF;

namespace Application.Service;

public class EntreeService : IEntreeService
{
    private readonly IEntreeRepository _entreeRepository;
    public EntreeService(IEntreeRepository entreeRepository) => _entreeRepository = entreeRepository;

    // Le masquage du motif ("Indisponible") est fait dans CalendrierService,
    // car il dépend de l'organigramme.
    public async Task<List<Entree>> GetAllAsync() => await _entreeRepository.GetAllAsync();

    public async Task<Entree> CreateAsync(Entree entree)
    {
        return await _entreeRepository.AddAsync(entree);
    }

    public async Task<Entree?> GetByIdAsync(int id) => await _entreeRepository.GetByIdAsync(id);

    public async Task UpdateAsync(Entree entree) => await _entreeRepository.UpdateAsync(entree);

    public async Task DeleteAsync(Entree entree) => await _entreeRepository.DeleteAsync(entree);
}