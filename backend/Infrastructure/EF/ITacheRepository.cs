using Domain;

namespace Infrastructure.EF;

public interface ITacheRepository
{
    Task<List<Tache>> GetAllAsync();
    Task<Tache> AddAsync(Tache tache);
    Task<Tache?> GetByIdAsync(int id);
    Task UpdateAsync(Tache tache);
    Task DeleteAsync(Tache tache);
    Task<TacheCommentaire> AddCommentaireAsync(TacheCommentaire commentaire);
}