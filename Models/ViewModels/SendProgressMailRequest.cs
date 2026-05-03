using System.ComponentModel.DataAnnotations;

namespace QuestLog.Models.ViewModels;

public class SendProgressMailRequest
{
    [Required]
    [EmailAddress]
    public string To { get; set; } = string.Empty;

    [StringLength(120)]
    public string Subject { get; set; } = "Rapport d'avancement QuestLog";
}
