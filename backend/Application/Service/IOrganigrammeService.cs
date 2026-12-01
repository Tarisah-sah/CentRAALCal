namespace Application.Service;

public interface IOrganigrammeService
{
    /// <summary>
    /// Renvoie les identifiants de toutes les personnes situées sous <paramref name="userId"/>
    /// dans l'organigramme, à tous les niveaux (N-1, N-2, ...). La personne elle-même n'est pas incluse.
    /// </summary>
    Task<HashSet<int>> GetPerimetreAsync(int userId);

    /// <summary>Calcule le périmètre de chaque utilisateur en une seule passe (utile pour lister les profils).</summary>
    Task<Dictionary<int, HashSet<int>>> GetTousLesPerimetresAsync();
}