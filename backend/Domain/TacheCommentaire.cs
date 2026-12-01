using System.ComponentModel.DataAnnotations;

namespace Domain;

// Fil de commentaires d'une tâche (distinct des commentaires de publications du portail)
public class TacheCommentaire
{
    [Key]
    public int CommentaireId { get; set; }
    public int TacheId { get; set; }
    public int UserId { get; set; }
    public string Contenu { get; set; } = null!;
    public DateTime DateCreation { get; set; }

    public Tache Tache { get; set; } = null!;
    public Utilisateur Utilisateur { get; set; } = null!;
}