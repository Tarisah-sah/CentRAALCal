using Domain;

namespace Application.Service;

public interface IEventService
{
    Task<List<Event>> GetAllEventsAsync();
    Task<Event?> GetEventByIdAsync(int id);
    Task<Event> CreateAsync(Event newEvent);
    Task UpdateAsync(Event newEvent);
    Task DeleteAsync(Event newEvent);
}