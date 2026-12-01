using Domain;
using Infrastructure.EF;

namespace Application.Service;

public class RendezVousService : IRendezVousService
{
    private readonly IRendezVousRepository _repo;
    public RendezVousService(IRendezVousRepository repo) => _repo = repo;
    public async Task<List<RendezVous>> GetAllAsync() => await _repo.GetAllAsync();
    public async Task<RendezVous> CreateAsync(RendezVous rdv)
    {
        return await _repo.AddAsync(rdv);
    }

    public async Task<RendezVous?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

    public async Task UpdateAsync(RendezVous rdv) => await _repo.UpdateAsync(rdv);

    public async Task DeleteAsync(RendezVous rdv) => await _repo.DeleteAsync(rdv);
}