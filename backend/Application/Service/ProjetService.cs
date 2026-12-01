using Domain;
using Infrastructure.EF;

namespace Application.Service;

public class ProjetService : IProjetService
{
    private readonly IProjetRepository _repo;
    public ProjetService(IProjetRepository repo) => _repo = repo;
    public async Task<List<Projet>> GetAllAsync() => await _repo.GetAllAsync();
}