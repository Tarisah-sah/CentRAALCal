using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateEventDto
{
    [Required]
    public string Titre { get; set; } = null!;
    [Required]
    public string Lieu { get; set; } = null!;
    [Required]
    public DateTime EventDate { get; set; }
    public string? Note { get; set; }
    [Required]
    public int UserId { get; set; }
    public List<int> ParticipantIds { get; set; } = new();
    public bool PublierSurPortail { get; set; } = false; // Option bonus très appréciée en démo !
}