using System.ComponentModel.DataAnnotations;
namespace QuestLog.Models;

public class Quete
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Le titre est requis")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Le titre doit contenir entre 3 et 100 caracteres")]
    public string Titre { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "La description est requise")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 500 caracteres")]
    public string Description { get; set; } = string.Empty;
    
    [Range(1, 10, ErrorMessage = "La difficulte doit etre entre 1 et 10")]
    public int Difficulty { get; set; } = 1;
    
    public virtual bool EstMathematique => false;

    [StringLength(200)]
    public string? ReponseA { get; set; }

    [StringLength(200)]
    public string? ReponseB { get; set; }

    [StringLength(200)]
    public string? ReponseC { get; set; }

    [StringLength(200)]
    public string? ReponseD { get; set; }

    [StringLength(1)]
    public string? BonneReponse { get; set; }

    public virtual ICollection<SessionQuete> SessionsQuetes { get; set; } = new List<SessionQuete>();
    public virtual ICollection<FavoriQuete> FavorisQuetes { get; set; } = new List<FavoriQuete>();
    public virtual ICollection<SignalementQuete> SignalementsQuetes { get; set; } = new List<SignalementQuete>();
    
    public int GetValeurQuete()
    {
        return Difficulty * 10;
    }

    public bool ValiderQuete()
    {
        return !string.IsNullOrWhiteSpace(Titre) && Difficulty is >= 1 and <= 10;
    }

    public virtual bool VerifierReponseCulture(string? reponse)
    {
        return !EstMathematique
            && !string.IsNullOrWhiteSpace(BonneReponse)
            && string.Equals(BonneReponse, reponse, StringComparison.OrdinalIgnoreCase);
    }
}
