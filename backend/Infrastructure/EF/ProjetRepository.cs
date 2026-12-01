using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF;

public class ProjetRepository : IProjetRepository
{
    private readonly RaalCalDbContext _context;
    public ProjetRepository(RaalCalDbContext context) => _context = context;

    public async Task<List<Projet>> GetAllAsync() =>
        await _context.Projets.OrderBy(p => p.Echeance).AsNoTracking().ToListAsync();
}