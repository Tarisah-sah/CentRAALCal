using Domain;

namespace Application.Service;

public interface IProjetService
{
    Task<List<Projet>> GetAllAsync();
}