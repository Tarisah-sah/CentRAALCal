using Domain;
using Infrastructure.EF;

namespace Application.Service;

public class OrganigrammeService : IOrganigrammeService
{
    private readonly IUtilisateurRepository _utilisateurRepository;

    public OrganigrammeService(IUtilisateurRepository utilisateurRepository)
    {
        _utilisateurRepository = utilisateurRepository;
    }

    public async Task<HashSet<int>> GetPerimetreAsync(int userId)
    {
        var utilisateurs = await _utilisateurRepository.GetAllAsync();
        return CalculerPerimetre(userId, IndexerParManager(utilisateurs));
    }

    public async Task<Dictionary<int, HashSet<int>>> GetTousLesPerimetresAsync()
    {
        var utilisateurs = await _utilisateurRepository.GetAllAsync();
        var parManager = IndexerParManager(utilisateurs);
        return utilisateurs.ToDictionary(u => u.UserId, u => CalculerPerimetre(u.UserId, parManager));
    }

    private static ILookup<int, int> IndexerParManager(IEnumerable<Utilisateur> utilisateurs) =>
        utilisateurs
            .Where(u => u.ManagerId.HasValue)
            .ToLookup(u => u.ManagerId!.Value, u => u.UserId);

    // Parcours en largeur de l'arbre à partir de userId.
    // Le club compte peu de personnes : on travaille en mémoire. Avec beaucoup plus d'utilisateurs,
    // une requête SQL récursive (CTE "WITH ... AS") ferait le même travail côté base.
    private static HashSet<int> CalculerPerimetre(int userId, ILookup<int, int> parManager)
    {
        var perimetre = new HashSet<int>();
        var aVisiter = new Queue<int>(parManager[userId]);

        while (aVisiter.Count > 0)
        {
            var id = aVisiter.Dequeue();
            // Add renvoie false si déjà vu : protège contre un cycle dans les données
            if (id == userId || !perimetre.Add(id)) continue;
            foreach (var sub in parManager[id]) aVisiter.Enqueue(sub);
        }

        return perimetre;
    }
}