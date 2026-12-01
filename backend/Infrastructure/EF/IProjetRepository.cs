using Domain;

namespace Infrastructure.EF;

public interface IProjetRepository
{
    Task<List<Projet>> GetAllAsync();
}