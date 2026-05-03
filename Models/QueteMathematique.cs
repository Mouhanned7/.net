using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.RegularExpressions;

namespace QuestLog.Models;

public class QueteMathematique : Quete
{
    public override bool EstMathematique => true;

    [Required(ErrorMessage = "Les nombres autorises sont requis")]
    [StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Les operateurs autorises sont requis")]
    [StringLength(20)]
    public string Operateurs { get; set; } = "+,-,*,/";

    [StringLength(200)]
    public string SolutionAttendue { get; set; } = string.Empty;

    public bool VerifierSolution(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression) || !UtiliseSeulementValeursAutorisees(expression))
        {
            return false;
        }

        try
        {
            var result = Convert.ToDouble(new DataTable().Compute(expression, null));
            var expected = Convert.ToDouble(new DataTable().Compute(SolutionAttendue, null));
            return Math.Abs(result - expected) < 0.0001;
        }
        catch
        {
            return false;
        }
    }

    private bool UtiliseSeulementValeursAutorisees(string expression)
    {
        var nombresAutorises = Regex.Matches(Nombres, @"-?\d+")
            .Select(m => m.Value)
            .ToHashSet();

        var nombresSaisis = Regex.Matches(expression, @"-?\d+")
            .Select(m => m.Value);

        if (nombresSaisis.Any(n => !nombresAutorises.Contains(n)))
        {
            return false;
        }

        var operateursAutorises = Operateurs.Where(c => "+-*/".Contains(c)).ToHashSet();
        return expression.All(c => char.IsWhiteSpace(c) || char.IsDigit(c) || c is '(' or ')' || operateursAutorises.Contains(c));
    }
}
