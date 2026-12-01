namespace API.DTOs;

public class UtilisateurDto
{
    public int UserId { get; set; }
    public string Nom { get; set; } = null!;
    public string Prenom { get; set; } = null!;
    public string NomComplet => $"{Prenom} {Nom}";
    public string Email { get; set; } = null!;
    public string Fonction { get; set; } = null!;
    public int ServiceId { get; set; }
    public string ServiceNom { get; set; } = null!;

    // Organigramme
    public int? ManagerId { get; set; }
    public string? ManagerNom { get; set; }
    public int NbPersonnesSousResponsabilite { get; set; } // tous niveaux
    public bool EstResponsable => NbPersonnesSousResponsabilite > 0;
}