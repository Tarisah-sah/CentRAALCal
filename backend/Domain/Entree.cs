using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Entree
{
    [Key]
    public int EntryId { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string TypeEntree { get; set; } = null!;
    public int UserId { get; set; }

    public Utilisateur Utilisateur { get; set; } = null!;
}