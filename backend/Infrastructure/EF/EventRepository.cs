using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF;

public class EventRepository : IEventRepository
{
    private readonly RaalCalDbContext _context;

    public EventRepository(RaalCalDbContext context)
    {
        _context = context;
    }

    public async Task<List<Event>> GetAllAsync()
    {
        return await _context.Events
            .Include(e => e.Utilisateur)
            .Include(e => e.Publications)
            .Include(e => e.EventParticipants)
            .ThenInclude(ep => ep.Utilisateur)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events
            .Include(e => e.Utilisateur)
            .Include(e => e.EventParticipants)
            .ThenInclude(ep => ep.Utilisateur)
            .FirstOrDefaultAsync(e => e.EventId == id);
    }

    public async Task<Event> AddAsync(Event newEvent)
    {
        _context.Events.Add(newEvent);
        await _context.SaveChangesAsync();
        return newEvent;
    }

    public async Task UpdateAsync(Event newEvent)
    {
        // L'entité vient de GetByIdAsync (suivie par EF) : ses changements sont détectés automatiquement
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Event newEvent)
    {
        _context.Events.Remove(newEvent);
        await _context.SaveChangesAsync();
    }
}