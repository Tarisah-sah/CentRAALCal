namespace Domain;

public class RdvTache
{
    public int RdvId { get; set; }
    public RendezVous RendezVous { get; set; } = null!;

    public int TacheId { get; set; }
    public Tache Tache { get; set; } = null!;
}