using System.ComponentModel.DataAnnotations;

namespace QuestLog.Models;

public class Badge
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Le nom est requis")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 50 caracteres")]
    public string Nom { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "La condition est requise")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "La condition doit contenir entre 5 et 200 caracteres")]
    public string ConditionDeclencheur { get; set; } = string.Empty;
    
    [StringLength(40)]
    public string Icone { get; set; } = "(medal)";
    
    public virtual ICollection<JoueurBadge> JoueurBadges { get; set; } = new List<JoueurBadge>();
}
