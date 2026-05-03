using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestLog.Data;
using QuestLog.Models;
using QuestLog.Models.ViewModels;

namespace QuestLog.Controllers
{
    public class HomeController : Controller
    {
        private readonly QuestLogContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(QuestLogContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var dashboard = new DashboardViewModel
            {
                NombreJoueurs = await _context.Joueurs.CountAsync(),
                NombreQuetes = await _context.Quetes.CountAsync(),
                NombreBadges = await _context.Badges.CountAsync(),
                TopJoueurs = await _context.Joueurs
                    .OrderByDescending(j => j.XPTotal)
                    .ThenByDescending(j => j.Niveau)
                    .Take(5)
                    .ToListAsync(),
                QuetesRecentes = await _context.Quetes
                    .OrderByDescending(q => q.Id)
                    .Take(5)
                    .ToListAsync()
            };

            return View(dashboard);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Classement()
        {
            var joueurs = await _context.Joueurs
                .OrderByDescending(j => j.XPTotal)
                .ThenByDescending(j => j.Niveau)
                .Take(5)
                .ToListAsync();

            return View(joueurs);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
