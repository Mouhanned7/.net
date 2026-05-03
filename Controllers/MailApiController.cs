using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestLog.Data;
using QuestLog.Models.ViewModels;
using QuestLog.Services;

namespace QuestLog.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/mail")]
public class MailApiController : ControllerBase
{
    private readonly QuestLogContext _context;
    private readonly MailService _mailService;

    public MailApiController(QuestLogContext context, MailService mailService)
    {
        _context = context;
        _mailService = mailService;
    }

    [HttpPost("joueurs/{id:int}/avancement")]
    public async Task<IActionResult> SendProgress(int id, SendProgressMailRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var joueur = await _context.Joueurs
            .Include(j => j.JoueurBadges)
            .ThenInclude(jb => jb.Badge)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (joueur == null)
        {
            return NotFound();
        }

        await _mailService.SendProgressAsync(joueur, request.To, request.Subject);
        return Ok(new { message = "Email d'avancement envoye avec succes." });
    }
}
