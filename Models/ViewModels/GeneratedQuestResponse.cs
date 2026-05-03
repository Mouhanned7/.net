namespace QuestLog.Models.ViewModels;

public class GeneratedQuestResponse
{
    public int? Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Difficulty { get; set; }
    public bool EstMathematique { get; set; }
    public string? Nombres { get; set; }
    public string? Operateurs { get; set; }
    public string? SolutionAttendue { get; set; }
    public string? ReponseA { get; set; }
    public string? ReponseB { get; set; }
    public string? ReponseC { get; set; }
    public string? ReponseD { get; set; }
    public string? BonneReponse { get; set; }
}
