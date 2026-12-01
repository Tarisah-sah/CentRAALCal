using Domain;
using Infrastructure.EF;

namespace Application.Service;

public class TacheService : ITacheService
{
    private readonly ITacheRepository _repo;
    public TacheService(ITacheRepository repo) => _repo = repo;
    public async Task<List<Tache>> GetAllAsync() => await _repo.GetAllAsync();
    public async Task<Tache> CreateAsync(Tache tache)
    {
        return await _repo.AddAsync(tache);
    }

    public async Task<Tache?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

    public async Task UpdateAsync(Tache tache) => await _repo.UpdateAsync(tache);

    public async Task DeleteAsync(Tache tache) => await _repo.DeleteAsync(tache);

    public async Task<TacheCommentaire> AjouterCommentaireAsync(TacheCommentaire commentaire)
    {
        commentaire.DateCreation = DateTime.Now;
        return await _repo.AddCommentaireAsync(commentaire);
    }
}