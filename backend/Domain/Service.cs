using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Service
{
    [Key]
    public int ServiceId { get; set; }
    public string ServiceNom { get; set; } = null!;

    public ICollection<Utilisateur> Utilisateurs { get; set; } = new List<Utilisateur>();
}