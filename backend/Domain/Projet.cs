using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Projet
{
    [Key]
    public int ProjetId { get; set; }
    public string NomProjet { get; set; } = null!;
    public DateTime Echeance { get; set; }

    public ICollection<Tache> Taches { get; set; } = new List<Tache>();
}