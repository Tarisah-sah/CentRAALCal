using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF;

public class HoraireRepository : IHoraireRepository
{
    private readonly RaalCalDbContext _context;
    public HoraireRepository(RaalCalDbContext context) => _context = context;

    public async Task<List<Horaire>> GetByUtilisateursAsync(IEnumerable<int> userIds)
    {
        var ids = userIds.ToList();
        return await _context.Horaires
            .Where(h => ids.Contains(h.UserId))
            .OrderBy(h => h.JourSemaine).ThenBy(h => h.HeureDebut)
            .AsNoTracking()
            .ToListAsync();
    }
}