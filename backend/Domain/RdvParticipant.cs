namespace Domain;

public class RdvParticipant
{
    public int RdvId { get; set; }
    public RendezVous RendezVous { get; set; } = null!;

    public int UserId { get; set; }
    public Utilisateur Utilisateur { get; set; } = null!;
}