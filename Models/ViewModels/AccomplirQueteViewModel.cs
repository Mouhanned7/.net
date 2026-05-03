using System.ComponentModel.DataAnnotations;

namespace QuestLog.Models.ViewModels;

public class AccomplirQueteViewModel
{
    public int QueteId { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool EstMathematique { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Operateurs { get; set; } = string.Empty;
    public string SolutionCible { get; set; } = string.Empty;
    public string? ReponseA { get; set; }
    public string? ReponseB { get; set; }
    public string? ReponseC { get; set; }
    public string? ReponseD { get; set; }

    public int JoueurId { get; set; }
    public string JoueurPseudo { get; set; } = string.Empty;

    public string? Expression { get; set; }
    public string? ReponseCulture { get; set; }
}
