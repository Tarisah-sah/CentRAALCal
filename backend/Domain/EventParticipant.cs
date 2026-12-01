namespace Domain;

public class EventParticipant
{
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    public int UserId { get; set; }
    public Utilisateur Utilisateur { get; set; } = null!;
}