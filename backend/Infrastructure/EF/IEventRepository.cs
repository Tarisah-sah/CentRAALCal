using Domain;

namespace Infrastructure.EF;

public interface IEventRepository
{
    Task<List<Event>> GetAllAsync();
    Task<Event?> GetByIdAsync(int id);
    Task<Event> AddAsync(Event newEvent);
    Task UpdateAsync(Event newEvent);
    Task DeleteAsync(Event newEvent);
}