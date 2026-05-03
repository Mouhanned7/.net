using QuestLog.Models;

namespace QuestLog.Models.ViewModels;

public class DashboardViewModel
{
    public int NombreJoueurs { get; set; }
    public int NombreQuetes { get; set; }
    public int NombreBadges { get; set; }
    public List<Joueur> TopJoueurs { get; set; } = new List<Joueur>();
    public List<Quete> QuetesRecentes { get; set; } = new List<Quete>();
}
