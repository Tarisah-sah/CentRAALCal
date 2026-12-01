using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF;

public class TacheRepository : ITacheRepository
{
    private readonly RaalCalDbContext _context;
    public TacheRepository(RaalCalDbContext context) => _context = context;

    public async Task<List<Tache>> GetAllAsync() =>
        await _context.Taches
            .Include(t => t.Responsable)
            .Include(t => t.Projet)
            .Include(t => t.TacheParticipants).ThenInclude(tp => tp.Utilisateur)
            .Include(t => t.RdvTaches).ThenInclude(rt => rt.RendezVous)
            .Include(t => t.Commentaires).ThenInclude(c => c.Utilisateur)
            .AsSplitQuery() // évite une requête unique énorme avec 4 collections incluses
            .AsNoTracking()
            .ToListAsync();

    public async Task<Tache> AddAsync(Tache tache)
    {
        _context.Taches.Add(tache);
        await _context.SaveChangesAsync();
        return tache;
    }

    // Chargé avec suivi (tracking) pour pouvoir être modifié puis sauvegardé
    public async Task<Tache?> GetByIdAsync(int id) =>
        await _context.Taches
            .Include(t => t.TacheParticipants) // nécessaire pour remplacer la liste des participants
            .FirstOrDefaultAsync(x => x.TacheId == id);

    public async Task UpdateAsync(Tache tache)
    {
        // L'entité vient de GetByIdAsync (suivie par EF) : ses changements sont détectés automatiquement
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Tache tache)
    {
        _context.Taches.Remove(tache);
        await _context.SaveChangesAsync();
    }

    public async Task<TacheCommentaire> AddCommentaireAsync(TacheCommentaire commentaire)
    {
        _context.TacheCommentaires.Add(commentaire);
        await _context.SaveChangesAsync();
        return commentaire;
    }
}