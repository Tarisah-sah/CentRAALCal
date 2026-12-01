using Domain;

namespace Application.Service;

public interface IRendezVousService
{
    Task<List<RendezVous>> GetAllAsync();
    Task<RendezVous> CreateAsync(RendezVous rdv);
    Task<RendezVous?> GetByIdAsync(int id);
    Task UpdateAsync(RendezVous rdv);
    Task DeleteAsync(RendezVous rdv);
}