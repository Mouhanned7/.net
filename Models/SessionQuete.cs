namespace QuestLog.Models;

public class SessionQuete
{
    public int Id { get; set; }
    public DateTime DateDebut { get; set; } = DateTime.Now;
    public DateTime? DateFin { get; set; }
    public int DureeMinutes { get; set; }
    public int ScoreObtenu { get; set; }
    public bool Reussie { get; set; }

    public int JoueurId { get; set; }
    public int QueteId { get; set; }

    public virtual Joueur? Joueur { get; set; }
    public virtual Quete? Quete { get; set; }
}
