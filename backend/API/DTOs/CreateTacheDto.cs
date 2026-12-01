using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateTacheDto
{
    [Required]
    public string Titre { get; set; } = null!;
    [Required]
    public int ResponsableId { get; set; }
    [Required]
    public DateTime Echeance { get; set; }
    public string Status { get; set; } = "Pas commencé";
    public string? Notes { get; set; }
    public int? ProjetId { get; set; }
    public List<int> ParticipantIds { get; set; } = new();
}