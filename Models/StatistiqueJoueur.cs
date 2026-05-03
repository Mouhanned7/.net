namespace QuestLog.Models;

public class StatistiqueJoueur
{
    public int Id { get; set; }
    public int NombreQuetesTerminees { get; set; }
    public int NombreQuetesMathematiques { get; set; }
    public int NombreQuetesCulturelles { get; set; }
    public double TauxReussite { get; set; }
    public int TempsTotalJeu { get; set; }

    public int JoueurId { get; set; }
    public virtual Joueur? Joueur { get; set; }
}
