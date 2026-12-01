using Domain;

namespace Infrastructure.EF;

public interface IUtilisateurRepository
{
    Task<List<Utilisateur>> GetAllAsync();
    Task<Utilisateur?> GetByIdAsync(int id);
}