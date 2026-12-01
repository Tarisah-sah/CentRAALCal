using Domain;

namespace Application.Service;

public interface ITacheService
{
    Task<List<Tache>> GetAllAsync();
    Task<Tache> CreateAsync(Tache tache);
    Task<Tache?> GetByIdAsync(int id);
    Task UpdateAsync(Tache tache);
    Task DeleteAsync(Tache tache);
    Task<TacheCommentaire> AjouterCommentaireAsync(TacheCommentaire commentaire);
}