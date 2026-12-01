using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF;

public class EntreeRepository : IEntreeRepository
{
    private readonly RaalCalDbContext _context;
    public EntreeRepository(RaalCalDbContext context) => _context = context;

    public async Task<List<Entree>> GetAllAsync() =>
        await _context.Entrees
            .Include(e => e.Utilisateur)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Entree> AddAsync(Entree entree)
    {
        _context.Entrees.Add(entree);
        await _context.SaveChangesAsync();
        return entree;
    }

    // Chargé avec suivi (tracking) pour pouvoir être modifié puis sauvegardé
    public async Task<Entree?> GetByIdAsync(int id) =>
        await _context.Entrees.FirstOrDefaultAsync(x => x.EntryId == id);

    public async Task UpdateAsync(Entree entree)
    {
        // L'entité vient de GetByIdAsync (suivie par EF) : ses changements sont détectés automatiquement
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Entree entree)
    {
        _context.Entrees.Remove(entree);
        await _context.SaveChangesAsync();
    }
}