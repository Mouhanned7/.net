using System.ComponentModel.DataAnnotations;

namespace QuestLog.Models;

public class Joueur
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Le pseudo est requis")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Le pseudo doit contenir entre 2 et 50 caracteres")]
    public string Pseudo { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "La classe est requise")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "La classe doit contenir entre 2 et 30 caracteres")]
    public string Classe { get; set; } = string.Empty;
    
    [Range(1, 100, ErrorMessage = "Le niveau doit etre entre 1 et 100")]
    public int Niveau { get; set; } = 1;
    
    [Range(0, 100000, ErrorMessage = "L'XP doit etre positive")]
    public int XPTotal { get; set; } = 0;

    public int? UtilisateurId { get; set; }
    public virtual Utilisateur? Utilisateur { get; set; }
    
    public virtual ICollection<JoueurBadge> JoueurBadges { get; set; } = new List<JoueurBadge>();
    public virtual ICollection<SessionQuete> SessionsQuetes { get; set; } = new List<SessionQuete>();
    public virtual ICollection<FavoriQuete> FavorisQuetes { get; set; } = new List<FavoriQuete>();
    public virtual ICollection<SignalementQuete> SignalementsQuetes { get; set; } = new List<SignalementQuete>();
    public virtual StatistiqueJoueur? StatistiqueJoueur { get; set; }

    public void CalculerNiveau()
    {
        Niveau = 1 + (XPTotal / 100);
    }
    
    public void AjouterXP(int xp)
    {
        if (xp <= 0)
        {
            return;
        }

        XPTotal += xp;
        CalculerNiveau();
    }
}
