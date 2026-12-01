using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateEntreeDto
{
    [Required]
    public DateTime DateDebut { get; set; }
    [Required]
    public DateTime DateFin { get; set; }
    [Required]
    public string TypeEntree { get; set; } = null!; // "Congé", "Maladie", "Télétravail", "Autre"
    [Required]
    public int UserId { get; set; }
}