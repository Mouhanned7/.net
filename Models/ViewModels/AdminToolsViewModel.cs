using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuestLog.Models;

namespace QuestLog.Models.ViewModels;

public class AdminToolsViewModel
{
    public GenerateQuestRequest GenerateQuest { get; set; } = new();
    public SendProgressToolRequest Mail { get; set; } = new();
    public SelectList? Joueurs { get; set; }
    public List<SignalementQuete> Signalements { get; set; } = new();
    public int NombreSessions { get; set; }
    public int NombreFavoris { get; set; }
    public string? Message { get; set; }
    public string? Error { get; set; }
}

public class SendProgressToolRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un joueur")]
    public int JoueurId { get; set; }

    [Required(ErrorMessage = "L'email destinataire est requis")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    public string To { get; set; } = string.Empty;

    [StringLength(120)]
    public string Subject { get; set; } = "Rapport d'avancement QuestLog";
}
