using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateRendezVousDto
{
    [Required]
    public string Titre { get; set; } = null!;
    [Required]
    public string Lieu { get; set; } = null!;
    [Required]
    public DateTime RdvDate { get; set; }
    public string? Note { get; set; }
    [Required]
    public int UserId { get; set; }
    public List<int> ParticipantIds { get; set; } = new();
    public List<int> TacheIds { get; set; } = new(); // Permet de relier le RDV à des tâches existantes
}