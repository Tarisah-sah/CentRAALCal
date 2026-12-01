using System.ComponentModel.DataAnnotations;

namespace Domain;

/// <summary>
/// Une plage de travail habituelle d'une personne (ex : lundi 08:30-12:00).
/// Plusieurs plages par jour sont possibles (matin / après-midi). Un jour sans plage = jour non travaillé.
/// </summary>
public class Horaire
{
    [Key]
    public int HoraireId { get; set; }
    public int UserId { get; set; }
    public byte JourSemaine { get; set; } 
    public TimeSpan HeureDebut { get; set; }
    public TimeSpan HeureFin { get; set; }

    public Utilisateur Utilisateur { get; set; } = null!;
}