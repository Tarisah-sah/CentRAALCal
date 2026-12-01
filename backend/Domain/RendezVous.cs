using System.ComponentModel.DataAnnotations;

namespace Domain;

public class RendezVous
{
    [Key]
    public int RdvId { get; set; }
    public string Titre { get; set; } = null!;
    public string Lieu { get; set; } = null!;
    public DateTime RdvDate { get; set; }
    public string? Note { get; set; }
    public int UserId { get; set; }

    public Utilisateur Utilisateur { get; set; } = null!;

    public ICollection<RdvParticipant> RdvParticipants { get; set; } = new List<RdvParticipant>();
    public ICollection<RdvTache> RdvTaches { get; set; } = new List<RdvTache>();
}