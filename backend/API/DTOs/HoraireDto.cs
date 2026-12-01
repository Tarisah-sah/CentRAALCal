namespace API.DTOs;

public class HorairePersonneDto
{
    public int UserId { get; set; }
    public string NomComplet { get; set; } = null!;
    public string Fonction { get; set; } = null!;
    public List<PlageHoraireDto> Plages { get; set; } = new();
}

public class PlageHoraireDto
{
    public int JourSemaine { get; set; }          // 1 = lundi ... 7 = dimanche
    public string HeureDebut { get; set; } = null!; // "08:30"
    public string HeureFin { get; set; } = null!;   // "12:00"
}