using Domain;

namespace Infrastructure.EF;

public interface IRendezVousRepository
{
    Task<List<RendezVous>> GetAllAsync();
    Task<RendezVous> AddAsync(RendezVous rdv);
    Task<RendezVous?> GetByIdAsync(int id);
    Task UpdateAsync(RendezVous rdv);
    Task DeleteAsync(RendezVous rdv);
}