namespace API.DTOs;

public class CalendarDto
{
    public string Id { get; set; } = null!; // ex: "event-1", "entree-2", "rdv-1", "tache-3"
    public string Title { get; set; } = null!;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string Category { get; set; } = null!; // "Event", "Entree", "RendezVous", "Tache"
    public string? SubType { get; set; } // "Congé", "Maladie", "Télétravail", "En cours"...
    public string? Description { get; set; }
    public string? Location { get; set; }
    public string OwnerName { get; set; } = null!;
    public List<string> Participants { get; set; } = new();
    public List<string> LinkedItems { get; set; } = new(); // Tâches liées à un RDV ou Publication liée à un Event

    // Calculé côté serveur selon l'organigramme : le front affiche Modifier / Supprimer seulement si true
    public bool PeutModifier { get; set; }

    // Identifiants utiles pour pré-remplir le formulaire de modification
    public int ProprietaireId { get; set; }              // auteur, organisateur ou porteur de la tâche
    public List<int> ParticipantIds { get; set; } = new();
    public int? ProjetId { get; set; }                   // tâches uniquement
    public List<int> TacheIdsLiees { get; set; } = new(); // rendez-vous uniquement

    // Fil de commentaires (tâches uniquement)
    public List<CommentaireDto> Commentaires { get; set; } = new();
}

public class CommentaireDto
{
    public int CommentaireId { get; set; }
    public string Auteur { get; set; } = null!;
    public string Contenu { get; set; } = null!;
    public DateTime DateCreation { get; set; }
}