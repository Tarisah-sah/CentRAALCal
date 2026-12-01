namespace Domain;

public class TacheParticipant
{
    public int TacheId { get; set; }
    public Tache Tache { get; set; } = null!;

    public int UserId { get; set; }
    public Utilisateur Utilisateur { get; set; } = null!;
}