using Domain;
using Infrastructure.EF;

namespace Application.Service;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;

    public EventService(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<List<Event>> GetAllEventsAsync()
    {
        // Ici tu pourras ajouter tes règles métier (filtrage par service, droits, etc.)
        return await _eventRepository.GetAllAsync();
    }

    public async Task<Event?> GetEventByIdAsync(int id)
    {
        return await _eventRepository.GetByIdAsync(id);
    }
    
    public async Task<Event> CreateAsync(Event newEvent)
    {
        return await _eventRepository.AddAsync(newEvent);
    }

    public async Task UpdateAsync(Event newEvent) => await _eventRepository.UpdateAsync(newEvent);

    public async Task DeleteAsync(Event newEvent) => await _eventRepository.DeleteAsync(newEvent);
}