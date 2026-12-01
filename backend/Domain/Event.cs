using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Event
{
    [Key]
    public int EventId { get; set; }
    public string Titre { get; set; } = null!;
    public string Lieu { get; set; } = null!;
    public DateTime EventDate { get; set; }
    public string? Note { get; set; }
    public int UserId { get; set; }

    public Utilisateur Utilisateur { get; set; } = null!;
    public ICollection<EventParticipant> EventParticipants { get; set; } = new List<EventParticipant>();
    public ICollection<Publication> Publications { get; set; } = new List<Publication>();
}