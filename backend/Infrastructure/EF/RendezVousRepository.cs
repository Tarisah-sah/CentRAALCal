using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF;

public class RendezVousRepository : IRendezVousRepository
{
    private readonly RaalCalDbContext _context;
    public RendezVousRepository(RaalCalDbContext context) => _context = context;

    public async Task<List<RendezVous>> GetAllAsync() =>
        await _context.RendezVous
            .Include(r => r.Utilisateur)
            .Include(r => r.RdvParticipants).ThenInclude(rp => rp.Utilisateur)
            .Include(r => r.RdvTaches).ThenInclude(rt => rt.Tache)
            .AsNoTracking()
            .ToListAsync();

    public async Task<RendezVous> AddAsync(RendezVous rdv)
    {
        _context.RendezVous.Add(rdv);
        await _context.SaveChangesAsync();
        return rdv;
    }

    // Chargé avec suivi (tracking) pour pouvoir être modifié puis sauvegardé
    public async Task<RendezVous?> GetByIdAsync(int id) =>
        await _context.RendezVous
            .Include(r => r.RdvTaches) // nécessaire pour modifier les tâches reliées
            .FirstOrDefaultAsync(x => x.RdvId == id);

    public async Task UpdateAsync(RendezVous rdv)
    {
        // L'entité vient de GetByIdAsync (suivie par EF) : ses changements sont détectés automatiquement
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(RendezVous rdv)
    {
        _context.RendezVous.Remove(rdv);
        await _context.SaveChangesAsync();
    }
}