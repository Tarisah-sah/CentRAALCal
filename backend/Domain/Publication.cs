using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Publication
{
    [Key]
    public int PostId { get; set; }
    public int CreateurId { get; set; }
    public string? Legende { get; set; }
    public string? Image { get; set; }
    public DateTime DateCreation { get; set; }
    public int? EventId { get; set; }

    public Utilisateur Createur { get; set; } = null!;
    public Event? Event { get; set; }
}