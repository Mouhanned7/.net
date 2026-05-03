using System.ComponentModel.DataAnnotations;

namespace QuestLog.Models;

public class SignalementQuete
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le motif est requis")]
    [StringLength(80)]
    public string Motif { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public DateTime DateSignalement { get; set; } = DateTime.Now;
    public bool EstTraite { get; set; }

    public int JoueurId { get; set; }
    public int QueteId { get; set; }

    public virtual Joueur? Joueur { get; set; }
    public virtual Quete? Quete { get; set; }
}
