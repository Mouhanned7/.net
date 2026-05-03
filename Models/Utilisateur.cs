using System.ComponentModel.DataAnnotations;
using QuestLog.Models.Enums;

namespace QuestLog.Models;

public class Utilisateur
{
    public int Id { get; set; }

    [Required(ErrorMessage = "L'email est requis")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(64)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public UtilisateurRoleEnum Role { get; set; } = UtilisateurRoleEnum.Joueur;

    [StringLength(60)]
    public string NomAffiche { get; set; } = string.Empty;

    public virtual Joueur? Joueur { get; set; }
}
