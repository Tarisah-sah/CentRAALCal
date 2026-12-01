using Domain;

namespace Application.Service;

public interface IUtilisateurService
{
    Task<List<Utilisateur>> GetAllAsync();
    Task<Utilisateur?> GetByIdAsync(int id);
}