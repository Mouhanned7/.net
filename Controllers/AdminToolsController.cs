using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestLog.Data;
using QuestLog.Models.ViewModels;
using QuestLog.Services;

namespace QuestLog.Controllers;

[Authorize(Roles = "Admin")]
public class AdminToolsController : Controller
{
    private readonly QuestLogContext _context;
    private readonly AiQuestService _aiQuestService;
    private readonly MailService _mailService;

    public AdminToolsController(QuestLogContext context, AiQuestService aiQuestService, MailService mailService)
    {
        _context = context;
        _aiQuestService = aiQuestService;
        _mailService = mailService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await BuildViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateQuest(GenerateQuestRequest generateQuest)
    {
        if (!ModelState.IsValid)
        {
            var model = await BuildViewModel();
            model.GenerateQuest = generateQuest;
            return View("Index", await BuildViewModel(model));
        }

        var viewModel = await BuildViewModel();
        viewModel.GenerateQuest = generateQuest;

        try
        {
            var generated = await _aiQuestService.GenerateAsync(generateQuest);
            var quete = AiQuestService.ToEntity(generated);
            _context.Quetes.Add(quete);
            await _context.SaveChangesAsync();

            viewModel.Message = $"Quete IA ajoutee : {quete.Titre}";
        }
        catch (Exception ex)
        {
            viewModel.Error = ex.GetBaseException().Message;
        }

        return View("Index", viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendProgressMail(SendProgressToolRequest mail)
    {
        if (!ModelState.IsValid)
        {
            var model = await BuildViewModel();
            model.Mail = mail;
            return View("Index", await BuildViewModel(model));
        }

        var viewModel = await BuildViewModel();
        viewModel.Mail = mail;

        var joueur = await _context.Joueurs
            .Include(j => j.JoueurBadges)
            .ThenInclude(jb => jb.Badge)
            .FirstOrDefaultAsync(j => j.Id == mail.JoueurId);

        if (joueur == null)
        {
            viewModel.Error = "Joueur introuvable.";
            return View("Index", viewModel);
        }

        try
        {
            await _mailService.SendProgressAsync(joueur, mail.To, mail.Subject);
            viewModel.Message = $"Email envoye pour {joueur.Pseudo}.";
        }
        catch (Exception ex)
        {
            viewModel.Error = ex.GetBaseException().Message;
        }

        return View("Index", viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TraiterSignalement(int id)
    {
        var signalement = await _context.SignalementsQuetes.FindAsync(id);
        if (signalement == null)
        {
            return NotFound();
        }

        signalement.EstTraite = true;
        await _context.SaveChangesAsync();

        var model = await BuildViewModel();
        model.Message = "Signalement marque comme traite.";
        return View("Index", model);
    }

    private async Task<AdminToolsViewModel> BuildViewModel(AdminToolsViewModel? model = null)
    {
        model ??= new AdminToolsViewModel();
        var joueurs = await _context.Joueurs.OrderBy(j => j.Pseudo).ToListAsync();
        model.Joueurs = new SelectList(joueurs, "Id", "Pseudo", model.Mail.JoueurId);
        model.Signalements = await _context.SignalementsQuetes
            .Include(s => s.Joueur)
            .Include(s => s.Quete)
            .OrderBy(s => s.EstTraite)
            .ThenByDescending(s => s.DateSignalement)
            .Take(10)
            .ToListAsync();
        model.NombreSessions = await _context.SessionsQuetes.CountAsync();
        model.NombreFavoris = await _context.FavorisQuetes.CountAsync();
        return model;
    }
}
