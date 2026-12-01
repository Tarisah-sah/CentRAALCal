using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Tache
{
    [Key]
    public int TacheId { get; set; }
    public string Titre { get; set; } = null!;
    // "Responsable" au sens de l'énoncé : le porteur de la tâche (pas le responsable de département)
    public int ResponsableId { get; set; }
    public DateTime Echeance { get; set; }
    public string Status { get; set; } = null!;
    public string? Notes { get; set; }
    public int? ProjetId { get; set; }
    public DateTime DateCreation { get; set; }

    public Utilisateur Responsable { get; set; } = null!;
    public Projet? Projet { get; set; }

    public ICollection<TacheParticipant> TacheParticipants { get; set; } = new List<TacheParticipant>();
    public ICollection<RdvTache> RdvTaches { get; set; } = new List<RdvTache>();
    public ICollection<TacheCommentaire> Commentaires { get; set; } = new List<TacheCommentaire>();
}