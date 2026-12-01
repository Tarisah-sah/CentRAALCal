using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Utilisateur
{
    [Key]
    public int UserId { get; set; }
    public string Nom { get; set; } = null!;
    public string Prenom { get; set; } = null!;
    public string Email { get; set; } = null!;

    // Intitulé affiché (ex : "Présidente", "Responsable Marketing").
    // Les droits ne dépendent PAS de ce texte mais de la position dans l'organigramme.
    public string Fonction { get; set; } = null!;

    public int ServiceId { get; set; }

    // Organigramme : supérieur direct (N+1). Null = sommet de l'organigramme.
    public int? ManagerId { get; set; }

    public Service Service { get; set; } = null!;
    public Utilisateur? Manager { get; set; }
    public ICollection<Utilisateur> Subordonnes { get; set; } = new List<Utilisateur>();

    public ICollection<Event> EventsCrees { get; set; } = new List<Event>();
    public ICollection<EventParticipant> EventParticipants { get; set; } = new List<EventParticipant>();
    public ICollection<Publication> Publications { get; set; } = new List<Publication>();
    public ICollection<Tache> TachesAssignees { get; set; } = new List<Tache>();
    public ICollection<TacheParticipant> TacheParticipants { get; set; } = new List<TacheParticipant>();
    public ICollection<Entree> Entrees { get; set; } = new List<Entree>();
    public ICollection<RendezVous> RendezVousCrees { get; set; } = new List<RendezVous>();
    public ICollection<RdvParticipant> RdvParticipants { get; set; } = new List<RdvParticipant>();
    public ICollection<Horaire> Horaires { get; set; } = new List<Horaire>();
}