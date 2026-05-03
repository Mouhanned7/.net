using System.ComponentModel.DataAnnotations;

namespace QuestLog.Models;

public class FavoriQuete
{
    public int Id { get; set; }
    public DateTime DateAjout { get; set; } = DateTime.Now;

    public int JoueurId { get; set; }
    public int QueteId { get; set; }

    public virtual Joueur? Joueur { get; set; }
    public virtual Quete? Quete { get; set; }
}
