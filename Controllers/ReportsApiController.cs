using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestLog.Data;
using QuestLog.Services;

namespace QuestLog.Controllers;

[ApiController]
[Authorize]
[Route("api/reports")]
public class ReportsApiController : ControllerBase
{
    private readonly QuestLogContext _context;
    private readonly PdfReportService _pdfReportService;

    public ReportsApiController(QuestLogContext context, PdfReportService pdfReportService)
    {
        _context = context;
        _pdfReportService = pdfReportService;
    }

    [HttpGet("joueurs/{id:int}/historique.pdf")]
    public async Task<IActionResult> HistoriqueJoueur(int id)
    {
        var joueur = await _context.Joueurs
            .Include(j => j.JoueurBadges)
            .ThenInclude(jb => jb.Badge)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (joueur == null)
        {
            return NotFound();
        }

        var pdf = _pdfReportService.GeneratePlayerHistory(joueur);
        return File(pdf, "application/pdf", $"historique-{joueur.Pseudo}.pdf");
    }

    [HttpGet("classement.pdf")]
    public async Task<IActionResult> Classement()
    {
        var joueurs = await _context.Joueurs
            .OrderByDescending(j => j.XPTotal)
            .ThenByDescending(j => j.Niveau)
            .Take(5)
            .ToListAsync();

        var pdf = _pdfReportService.GenerateLeaderboard(joueurs);
        return File(pdf, "application/pdf", "classement-questlog.pdf");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("dashboard.pdf")]
    public async Task<IActionResult> Dashboard()
    {
        var pdf = _pdfReportService.GenerateDashboard(
            await _context.Joueurs.CountAsync(),
            await _context.Quetes.CountAsync(),
            await _context.Badges.CountAsync());

        return File(pdf, "application/pdf", "rapport-global-questlog.pdf");
    }
}
