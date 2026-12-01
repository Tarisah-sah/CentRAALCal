namespace API.DTOs;

public class TacheDto
{
    public int TacheId { get; set; }
    public string Titre { get; set; } = null!;
    public string Responsable { get; set; } = null!;
    public DateTime Echeance { get; set; }
    public string Status { get; set; } = null!;
    public string? Notes { get; set; }
    public string? ProjetNom { get; set; }
    public List<string> Participants { get; set; } = new();
}