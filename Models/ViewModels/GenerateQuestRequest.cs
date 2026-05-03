using System.ComponentModel.DataAnnotations;

namespace QuestLog.Models.ViewModels;

public class GenerateQuestRequest
{
    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string Theme { get; set; } = "fantasy";

    [Range(1, 10)]
    public int Difficulty { get; set; } = 3;

    public bool EstMathematique { get; set; }

    public bool SaveToDatabase { get; set; } = true;
}
