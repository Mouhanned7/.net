using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestLog.Data;
using QuestLog.Models;
using QuestLog.Models.ViewModels;
using QuestLog.Services;

namespace QuestLog.Controllers
{
    [Authorize]
    public class QuetesController : Controller
    {
        private readonly QuestLogContext _context;
        private readonly JoueurConnecteService _joueurConnecteService;

        public QuetesController(QuestLogContext context, JoueurConnecteService joueurConnecteService)
        {
            _context = context;
            _joueurConnecteService = joueurConnecteService;
        }

        // GET: Quetes
        public async Task<IActionResult> Index(bool? mathematique, int? difficulte)
        {
            IQueryable<Quete> quetes = _context.Quetes;

            if (mathematique.HasValue)
            {
                quetes = mathematique.Value
                    ? _context.QuetesMathematiques
                    : _context.QuetesCulturelles;
            }

            if (difficulte.HasValue)
            {
                quetes = quetes.Where(q => q.Difficulty == difficulte.Value);
            }

            ViewData["Mathematique"] = mathematique;
            ViewData["Difficulte"] = difficulte;
            return View(await quetes.OrderBy(q => q.Titre).ToListAsync());
        }

        // GET: Quetes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quete = await _context.Quetes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (quete == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Joueur"))
            {
                var joueur = await _joueurConnecteService.ObtenirOuCreerAsync(User);
                ViewData["EstFavori"] = await _context.FavorisQuetes.AnyAsync(f => f.JoueurId == joueur.Id && f.QueteId == quete.Id);
            }

            return View(quete);
        }

        // GET: Quetes/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Quetes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Titre,Description,Difficulty,EstMathematique,ReponseA,ReponseB,ReponseC,ReponseD,BonneReponse")] Quete quete)
        {
            NormaliserChampsParCategorie(quete);
            ValiderChampsQuete(quete);

            if (ModelState.IsValid)
            {
                Quete entity = ConstruireEntiteQuete(quete);

                _context.Add(entity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(quete);
        }

        // GET: Quetes/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quete = await _context.Quetes.FindAsync(id);
            if (quete == null)
            {
                return NotFound();
            }
            return View(quete);
        }

        // POST: Quetes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titre,Description,Difficulty,EstMathematique,ReponseA,ReponseB,ReponseC,ReponseD,BonneReponse")] Quete quete)
        {
            if (id != quete.Id)
            {
                return NotFound();
            }

            NormaliserChampsParCategorie(quete);
            ValiderChampsQuete(quete);

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = ConstruireEntiteQuete(quete);
                    _context.Update(entity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!QueteExists(quete.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(quete);
        }

        [Authorize(Roles = "Joueur")]
        public async Task<IActionResult> Accomplir(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quete = await _context.Quetes.FindAsync(id);
            if (quete == null)
            {
                return NotFound();
            }

            var joueur = await _joueurConnecteService.ObtenirOuCreerAsync(User);
            var model = ToAccomplirViewModel(quete);
            model.JoueurId = joueur.Id;
            model.JoueurPseudo = joueur.Pseudo;

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Joueur")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accomplir(AccomplirQueteViewModel model)
        {
            var quete = await _context.Quetes.FirstOrDefaultAsync(q => q.Id == model.QueteId);
            if (quete == null)
            {
                return NotFound();
            }

            var joueur = await _joueurConnecteService.ObtenirOuCreerAsync(User);

            if (quete is QueteMathematique queteMath && !queteMath.VerifierSolution(model.Expression ?? string.Empty))
            {
                ModelState.AddModelError(nameof(model.Expression), "Expression incorrecte ou valeurs non autorisees.");
            }
            else if (!quete.EstMathematique && !quete.VerifierReponseCulture(model.ReponseCulture))
            {
                ModelState.AddModelError(nameof(model.ReponseCulture), "Choisissez la bonne reponse.");
            }

            if (!ModelState.IsValid)
            {
                var hydrated = ToAccomplirViewModel(quete);
                hydrated.JoueurId = joueur.Id;
                hydrated.JoueurPseudo = joueur.Pseudo;
                hydrated.Expression = model.Expression;
                hydrated.ReponseCulture = model.ReponseCulture;
                return View(hydrated);
            }

            var xp = quete.GetValeurQuete();
            joueur.AjouterXP(xp);
            EnregistrerSessionReussie(joueur.Id, quete.Id, xp);

            await _context.SaveChangesAsync();
            await MettreAJourStatistiques(joueur.Id);
            await VerifierBadges(joueur.Id, quete);

            TempData["Success"] = "Quete accomplie avec succes. XP et badges mis a jour automatiquement.";
            return RedirectToAction(nameof(Details), new { id = quete.Id });
        }

        [HttpPost]
        [Authorize(Roles = "Joueur")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterFavori(int id)
        {
            if (!await _context.Quetes.AnyAsync(q => q.Id == id))
            {
                return NotFound();
            }

            var joueur = await _joueurConnecteService.ObtenirOuCreerAsync(User);
            var existe = await _context.FavorisQuetes.AnyAsync(f => f.JoueurId == joueur.Id && f.QueteId == id);
            if (!existe)
            {
                _context.FavorisQuetes.Add(new FavoriQuete { JoueurId = joueur.Id, QueteId = id });
                await _context.SaveChangesAsync();
                TempData["Success"] = "Quete ajoutee aux favoris.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [Authorize(Roles = "Joueur")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerFavori(int id)
        {
            var joueur = await _joueurConnecteService.ObtenirOuCreerAsync(User);
            var favori = await _context.FavorisQuetes.FirstOrDefaultAsync(f => f.JoueurId == joueur.Id && f.QueteId == id);
            if (favori != null)
            {
                _context.FavorisQuetes.Remove(favori);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Quete retiree des favoris.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [Authorize(Roles = "Joueur")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signaler(int id, string motif, string? description)
        {
            if (!await _context.Quetes.AnyAsync(q => q.Id == id))
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(motif))
            {
                TempData["Error"] = "Le motif du signalement est requis.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var joueur = await _joueurConnecteService.ObtenirOuCreerAsync(User);
            _context.SignalementsQuetes.Add(new SignalementQuete
            {
                JoueurId = joueur.Id,
                QueteId = id,
                Motif = motif.Trim(),
                Description = description?.Trim() ?? string.Empty
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Signalement envoye a l'administrateur.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize(Roles = "Joueur")]
        public async Task<IActionResult> AutreQuete(int id)
        {
            var autreQuete = await _context.Quetes
                .Where(q => q.Id != id)
                .OrderBy(q => Guid.NewGuid())
                .FirstOrDefaultAsync();

            if (autreQuete == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Accomplir), new { id = autreQuete.Id });
        }

        // GET: Quetes/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quete = await _context.Quetes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (quete == null)
            {
                return NotFound();
            }

            return View(quete);
        }

        // POST: Quetes/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var quete = await _context.Quetes.FirstOrDefaultAsync(q => q.Id == id);

            if (quete == null)
            {
                return NotFound();
            }

            _context.Quetes.Remove(quete);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Quete supprimee avec succes.";
            return RedirectToAction(nameof(Index));
        }

        private bool QueteExists(int id)
        {
            return _context.Quetes.Any(e => e.Id == id);
        }

        private static AccomplirQueteViewModel ToAccomplirViewModel(Quete quete)
        {
            return new AccomplirQueteViewModel
            {
                QueteId = quete.Id,
                Titre = quete.Titre,
                Description = quete.Description,
                EstMathematique = quete.EstMathematique,
                Nombres = (quete as QueteMathematique)?.Nombres ?? string.Empty,
                Operateurs = (quete as QueteMathematique)?.Operateurs ?? string.Empty,
                SolutionCible = CalculerSolutionCible((quete as QueteMathematique)?.SolutionAttendue),
                ReponseA = quete.ReponseA,
                ReponseB = quete.ReponseB,
                ReponseC = quete.ReponseC,
                ReponseD = quete.ReponseD
            };
        }

        private void ValiderChampsQuete(Quete quete)
        {
            if (quete.EstMathematique)
            {
                if (string.IsNullOrWhiteSpace(Request.Form["Nombres"]))
                {
                    ModelState.AddModelError("Nombres", "Les nombres autorises sont requis.");
                }

                if (string.IsNullOrWhiteSpace(Request.Form["SolutionAttendue"]))
                {
                    ModelState.AddModelError("SolutionAttendue", "La solution attendue est requise.");
                }

                return;
            }

            if (string.IsNullOrWhiteSpace(quete.ReponseA))
            {
                ModelState.AddModelError("ReponseA", "La reponse A est requise.");
            }

            if (string.IsNullOrWhiteSpace(quete.ReponseB))
            {
                ModelState.AddModelError("ReponseB", "La reponse B est requise.");
            }

            if (string.IsNullOrWhiteSpace(quete.ReponseC))
            {
                ModelState.AddModelError("ReponseC", "La reponse C est requise.");
            }

            if (string.IsNullOrWhiteSpace(quete.ReponseD))
            {
                ModelState.AddModelError("ReponseD", "La reponse D est requise.");
            }

            var bonneReponse = quete.BonneReponse?.Trim().ToUpperInvariant();
            if (bonneReponse is not ("A" or "B" or "C" or "D"))
            {
                ModelState.AddModelError("BonneReponse", "Choisissez la bonne reponse.");
            }
        }

        private static string CalculerSolutionCible(string? solutionAttendue)
        {
            if (string.IsNullOrWhiteSpace(solutionAttendue))
            {
                return string.Empty;
            }

            try
            {
                var resultat = new DataTable().Compute(solutionAttendue, null);
                return Convert.ToDouble(resultat).ToString("0.##");
            }
            catch
            {
                return solutionAttendue;
            }
        }

        private void EnregistrerSessionReussie(int joueurId, int queteId, int xp)
        {
            _context.SessionsQuetes.Add(new SessionQuete
            {
                JoueurId = joueurId,
                QueteId = queteId,
                DateDebut = DateTime.Now,
                DateFin = DateTime.Now,
                DureeMinutes = 1,
                ScoreObtenu = xp,
                Reussie = true
            });
        }

        private async Task MettreAJourStatistiques(int joueurId)
        {
            var sessions = await _context.SessionsQuetes
                .Include(s => s.Quete)
                .Where(s => s.JoueurId == joueurId)
                .ToListAsync();

            var statistiques = await _context.StatistiquesJoueurs.FirstOrDefaultAsync(s => s.JoueurId == joueurId);
            if (statistiques == null)
            {
                statistiques = new StatistiqueJoueur { JoueurId = joueurId };
                _context.StatistiquesJoueurs.Add(statistiques);
            }

            var terminees = sessions.Where(s => s.DateFin != null).ToList();
            statistiques.NombreQuetesTerminees = terminees.Count;
            statistiques.NombreQuetesMathematiques = terminees.Count(s => s.Quete?.EstMathematique == true);
            statistiques.NombreQuetesCulturelles = terminees.Count(s => s.Quete?.EstMathematique == false);
            statistiques.TempsTotalJeu = terminees.Sum(s => s.DureeMinutes);
            statistiques.TauxReussite = terminees.Count == 0 ? 0 : terminees.Count(s => s.Reussie) * 100.0 / terminees.Count;

            await _context.SaveChangesAsync();
        }

        private Quete ConstruireEntiteQuete(Quete quete)
        {
            if (quete.EstMathematique)
            {
                return new QueteMathematique
                {
                    Id = quete.Id,
                    Titre = quete.Titre,
                    Description = quete.Description,
                    Difficulty = quete.Difficulty,
                    Nombres = Request.Form["Nombres"].ToString(),
                    Operateurs = Request.Form["Operateurs"].ToString(),
                    SolutionAttendue = Request.Form["SolutionAttendue"].ToString()
                };
            }

            return NormaliserCulture(quete);
        }

        private static QueteCulturelle NormaliserCulture(Quete quete)
        {
            return new QueteCulturelle
            {
                Id = quete.Id,
                Titre = quete.Titre,
                Description = quete.Description,
                Difficulty = quete.Difficulty,
                ReponseA = quete.ReponseA,
                ReponseB = quete.ReponseB,
                ReponseC = quete.ReponseC,
                ReponseD = quete.ReponseD,
                BonneReponse = quete.BonneReponse?.Trim().ToUpperInvariant()
            };
        }

        private void NormaliserChampsParCategorie(Quete quete)
        {
            if (quete.EstMathematique)
            {
                quete.Description = "Question mathematique";
                ModelState.Remove(nameof(quete.Description));
            }
        }

        private async Task VerifierBadges(int joueurId, Quete quete)
        {
            await AssurerBadgesParDefaut();

            var idsBadges = await _context.JoueurBadges
                .Where(jb => jb.JoueurId == joueurId)
                .Select(jb => jb.BadgeId)
                .ToListAsync();

            await DonnerBadgeSiEligible(joueurId, "Curieux", true, idsBadges);
            await DonnerBadgeSiEligible(joueurId, "Cultive", !quete.EstMathematique, idsBadges);
            await DonnerBadgeSiEligible(joueurId, "Mathematicien", quete.EstMathematique, idsBadges);
            await _context.SaveChangesAsync();
        }

        private async Task AssurerBadgesParDefaut()
        {
            if (!await _context.Badges.AnyAsync(b => b.Nom == "Cultive"))
            {
                _context.Badges.Add(new Badge { Nom = "Cultive", ConditionDeclencheur = "Reussir 3 questions de culture", Icone = "/images/badges/culture.svg" });
            }

            if (!await _context.Badges.AnyAsync(b => b.Nom == "Mathematicien"))
            {
                _context.Badges.Add(new Badge { Nom = "Mathematicien", ConditionDeclencheur = "Reussir 3 quetes mathematiques", Icone = "/images/badges/math.svg" });
            }

            await _context.SaveChangesAsync();
        }

        private async Task DonnerBadgeSiEligible(int joueurId, string nomBadge, bool eligible, List<int> idsBadges)
        {
            if (!eligible)
            {
                return;
            }

            var badge = await _context.Badges.FirstAsync(b => b.Nom == nomBadge);
            if (!idsBadges.Contains(badge.Id))
            {
                _context.JoueurBadges.Add(new JoueurBadge { JoueurId = joueurId, BadgeId = badge.Id, DateObtention = DateTime.Now });
            }
        }
    }
}
