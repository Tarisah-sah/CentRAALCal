namespace API.DTOs;

public class RendezVousDto
{
    public int RdvId { get; set; }
    public string Titre { get; set; } = null!;
    public string Lieu { get; set; } = null!;
    public DateTime RdvDate { get; set; }
    public string? Note { get; set; }
    public string Organisateur { get; set; } = null!;
    public List<string> Participants { get; set; } = new();
    public List<string> TachesLiees { get; set; } = new();
}