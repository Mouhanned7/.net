using QuestLog.Models;

namespace QuestLog.Models.ViewModels;

public class ProfilJoueurViewModel
{
    public Joueur Joueur { get; set; } = new();
    public StatistiqueJoueur Statistiques { get; set; } = new();
    public List<FavoriQuete> Favoris { get; set; } = new();
    public List<SessionQuete> SessionsRecentes { get; set; } = new();
}
