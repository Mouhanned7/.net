using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestLog.Data;
using QuestLog.Models;
using QuestLog.Models.ViewModels;
using QuestLog.Services;

namespace QuestLog.Controllers;

[Authorize(Roles = "Joueur")]
public class ProfilController : Controller
{
    private readonly QuestLogContext _context;
    private readonly JoueurConnecteService _joueurConnecteService;

    public ProfilController(QuestLogContext context, JoueurConnecteService joueurConnecteService)
    {
        _context = context;
        _joueurConnecteService = joueurConnecteService;
    }

    public async Task<IActionResult> Index()
    {
        var joueurConnecte = await _joueurConnecteService.ObtenirOuCreerAsync(User);
        var joueur = await _context.Joueurs
            .Include(j => j.JoueurBadges)
            .ThenInclude(jb => jb.Badge)
            .FirstAsync(j => j.Id == joueurConnecte.Id);

        var statistiques = await _context.StatistiquesJoueurs
            .FirstOrDefaultAsync(s => s.JoueurId == joueur.Id)
            ?? new StatistiqueJoueur { JoueurId = joueur.Id };

        var model = new ProfilJoueurViewModel
        {
            Joueur = joueur,
            Statistiques = statistiques,
            Favoris = await _context.FavorisQuetes
                .Include(f => f.Quete)
                .Where(f => f.JoueurId == joueur.Id)
                .OrderByDescending(f => f.DateAjout)
                .ToListAsync(),
            SessionsRecentes = await _context.SessionsQuetes
                .Include(s => s.Quete)
                .Where(s => s.JoueurId == joueur.Id)
                .OrderByDescending(s => s.DateDebut)
                .Take(10)
                .ToListAsync()
        };

        return View(model);
    }
}
