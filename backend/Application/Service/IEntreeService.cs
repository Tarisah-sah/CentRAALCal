using Domain;

namespace Application.Service;

public interface IEntreeService
{
    Task<List<Entree>> GetAllAsync();
    Task<Entree> CreateAsync(Entree entree);
    Task<Entree?> GetByIdAsync(int id);
    Task UpdateAsync(Entree entree);
    Task DeleteAsync(Entree entree);
}