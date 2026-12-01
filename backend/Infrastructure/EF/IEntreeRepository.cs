using Domain;

namespace Infrastructure.EF;

public interface IEntreeRepository
{
    Task<List<Entree>> GetAllAsync();
    Task<Entree> AddAsync(Entree entree);
    Task<Entree?> GetByIdAsync(int id);
    Task UpdateAsync(Entree entree);
    Task DeleteAsync(Entree entree);
}