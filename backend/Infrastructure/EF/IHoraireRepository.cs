using Domain;

namespace Infrastructure.EF;

public interface IHoraireRepository
{
    Task<List<Horaire>> GetByUtilisateursAsync(IEnumerable<int> userIds);
}