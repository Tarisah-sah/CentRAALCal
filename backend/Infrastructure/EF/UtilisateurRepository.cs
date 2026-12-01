using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF;

public class UtilisateurRepository : IUtilisateurRepository
{
    private readonly RaalCalDbContext _context;

    public UtilisateurRepository(RaalCalDbContext context)
    {
        _context = context;
    }

    public async Task<List<Utilisateur>> GetAllAsync()
    {
        return await _context.Utilisateurs
            .Include(u => u.Service)
            .Include(u => u.Manager)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Utilisateur?> GetByIdAsync(int id)
    {
        return await _context.Utilisateurs
            .Include(u => u.Service)
            .Include(u => u.Manager)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == id);
    }
}