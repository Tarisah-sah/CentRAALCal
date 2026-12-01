namespace API.DTOs;

public class EntreeDto
{
    public int EntryId { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string TypeEntree { get; set; } = null!;
    public int UserId { get; set; }
    public string UtilisateurNom { get; set; } = null!;
}