namespace QuestLog.Models;

public class JoueurBadge
{
    public int Id { get; set; }
    public DateTime DateObtention { get; set; } = DateTime.Now;
    
    public int JoueurId { get; set; }
    public int BadgeId { get; set; }
    
    public virtual Joueur? Joueur { get; set; }
    public virtual Badge? Badge { get; set; }
}
