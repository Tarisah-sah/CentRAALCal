namespace API.DTOs;

public class EventDto
{
    public int EventId { get; set; }
    public string Titre { get; set; } = null!;
    public string Lieu { get; set; } = null!;
    public DateTime EventDate { get; set; }
    public string? Note { get; set; }
    public string Organisateur { get; set; } = null!;
    public List<string> Participants { get; set; } = new();
}