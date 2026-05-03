using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuestLog.Data;
using QuestLog.Models;

namespace QuestLog.Services;

public class JoueurConnecteService
{
    private readonly QuestLogContext _context;

    public JoueurConnecteService(QuestLogContext context)
    {
        _context = context;
    }

    public async Task<Joueur> ObtenirOuCreerAsync(ClaimsPrincipal user)
    {
        var utilisateurId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var utilisateur = int.TryParse(utilisateurId, out var id)
            ? await _context.Utilisateurs.FindAsync(id)
            : null;

        if (utilisateur != null)
        {
            var joueurLie = await _context.Joueurs.FirstOrDefaultAsync(j => j.UtilisateurId == utilisateur.Id);
            if (joueurLie != null)
            {
                return joueurLie;
            }
        }

        var pseudo = utilisateur?.NomAffiche?.Trim();
        if (string.IsNullOrWhiteSpace(pseudo))
        {
            pseudo = user.FindFirstValue(ClaimTypes.Email)?.Split('@')[0] ?? user.Identity?.Name ?? "Joueur";
        }

        var joueur = await _context.Joueurs.FirstOrDefaultAsync(j => j.Pseudo == pseudo);
        if (joueur != null)
        {
            if (utilisateur != null && joueur.UtilisateurId == null)
            {
                joueur.UtilisateurId = utilisateur.Id;
                await _context.SaveChangesAsync();
            }

            return joueur;
        }

        joueur = new Joueur
        {
            Pseudo = await CreerPseudoUnique(pseudo),
            Classe = "Aventurier",
            UtilisateurId = utilisateur?.Id
        };

        _context.Joueurs.Add(joueur);
        await _context.SaveChangesAsync();
        return joueur;
    }

    private async Task<string> CreerPseudoUnique(string pseudo)
    {
        if (!await _context.Joueurs.AnyAsync(j => j.Pseudo == pseudo))
        {
            return pseudo;
        }

        var suffixe = 2;
        while (await _context.Joueurs.AnyAsync(j => j.Pseudo == $"{pseudo} {suffixe}"))
        {
            suffixe++;
        }

        return $"{pseudo} {suffixe}";
    }
}
