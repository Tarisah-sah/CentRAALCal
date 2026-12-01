using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

// Champs modifiables de chaque type d'élément. Le propriétaire et les participants ne changent pas ici.

public class UpdateEntreeDto
{
    [Required] public DateTime DateDebut { get; set; }
    [Required] public DateTime DateFin { get; set; }
    [Required] public string TypeEntree { get; set; } = null!; // "Congé", "Maladie", "Télétravail", "Autre"
}

public class UpdateRendezVousDto
{
    [Required] public string Titre { get; set; } = null!;
    [Required] public string Lieu { get; set; } = null!;
    [Required] public DateTime RdvDate { get; set; }
    public string? Note { get; set; }
    public List<int> TacheIds { get; set; } = new(); // tâches reliées à ce rendez-vous
}

public class UpdateTacheDto
{
    [Required] public string Titre { get; set; } = null!;
    [Required] public DateTime Echeance { get; set; }
    [Required] public string Status { get; set; } = null!; // "Pas commencé", "En cours", "Terminé"
    public string? Notes { get; set; }

    // Une tâche peut être confiée à quelqu'un d'autre, changer de projet ou de participants
    [Required] public int ResponsableId { get; set; }
    public int? ProjetId { get; set; }
    public List<int> ParticipantIds { get; set; } = new();
}

public class CreateCommentaireDto
{
    [Required, StringLength(500, MinimumLength = 1)]
    public string Contenu { get; set; } = null!;
}

public class UpdateEventDto
{
    [Required] public string Titre { get; set; } = null!;
    [Required] public string Lieu { get; set; } = null!;
    [Required] public DateTime EventDate { get; set; }
    public string? Note { get; set; }
}