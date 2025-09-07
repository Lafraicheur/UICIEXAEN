// Controllers/AdminController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UICIEXAMEN.Data;
using UICIEXAMEN.Helpers;
using UICIEXAMEN.Models;
using UICIEXAMEN.Services;

namespace UICIEXAMEN.Controllers
{
    [AuthorizeRole(UserRole.Admin)]
    public class AdminController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IProjetService _projetService;
        private readonly EHousingContext _context;

        public AdminController(IUserService userService, IProjetService projetService, EHousingContext context)
        {
            _userService = userService;
            _projetService = projetService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                var dashboardData = await _projetService.GetDashboardDataAsync(userId, userRole);

                // Statistiques supplémentaires pour admin
                ViewBag.NombreUtilisateurs = await _context.Users.CountAsync(u => u.EstActif);
                ViewBag.NombreClients = await _context.Users.CountAsync(u => u.Role == UserRole.Client && u.EstActif);
                ViewBag.NombreIngenieurs = await _context.Users.CountAsync(u => u.Role == UserRole.Ingenieur && u.EstActif);
                ViewBag.NombreDocuments = await _context.DocumentsProjets.CountAsync();

                var projetsEnRetard = await _projetService.GetProjetsEnRetardAsync();
                ViewBag.ProjetsEnRetard = projetsEnRetard;

                return View(dashboardData);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement du tableau de bord administrateur.");
                return RedirectToAction("Dashboard", "Home");
            }
        }

        public async Task<IActionResult> Users()
        {
            try
            {
                var users = await _context.Users
                    .OrderByDescending(u => u.DateCreation)
                    .ToListAsync();

                return View(users);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement des utilisateurs.");
                return View(new List<User>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int userId)
        {
            try
            {
                var user = await _userService.GetByIdAsync(userId);
                if (user == null)
                {
                    return Json(new { success = false, message = "Utilisateur introuvable." });
                }

                if (user.Id == GetCurrentUserId())
                {
                    return Json(new { success = false, message = "Vous ne pouvez pas désactiver votre propre compte." });
                }

                user.EstActif = !user.EstActif;
                var success = await _userService.UpdateUserAsync(user);

                if (success)
                {
                    var status = user.EstActif ? "activé" : "désactivé";
                    return Json(new
                    {
                        success = true,
                        message = $"Utilisateur {status} avec succès !",
                        isActive = user.EstActif
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Erreur lors de la mise à jour du statut." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Erreur serveur." });
            }
        }

        public async Task<IActionResult> Logs(int page = 1, int pageSize = 50)
        {
            try
            {
                var totalLogs = await _context.LogsAcces.CountAsync();
                var logs = await _context.LogsAcces
                    .Include(l => l.User)
                    .OrderByDescending(l => l.DateTentative)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                ViewBag.CurrentPage = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalPages = (int)Math.Ceiling(totalLogs / (double)pageSize);
                ViewBag.TotalLogs = totalLogs;

                return View(logs);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement des logs.");
                return View(new List<LogAcces>());
            }
        }

        public async Task<IActionResult> ProjectHistory(int projetId)
        {
            try
            {
                var projet = await _projetService.GetByIdAsync(projetId);
                if (projet == null)
                {
                    ShowErrorMessage("Projet introuvable.");
                    return RedirectToAction("Index", "Projet");
                }

                var history = await _context.JournalProjets
                    .Include(j => j.User)
                    .Where(j => j.ProjetId == projetId)
                    .OrderByDescending(j => j.DateAction)
                    .ToListAsync();

                ViewBag.ProjetNom = projet.Nom;
                ViewBag.ProjetId = projetId;

                return View(history);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement de l'historique du projet.");
                return RedirectToAction("Index", "Projet");
            }
        }

        public async Task<IActionResult> Statistics()
        {
            try
            {
                // Statistiques par mois (12 derniers mois)
                var startDate = DateTime.Now.AddMonths(-12);
                var monthlyStats = await _context.Projets
                    .Where(p => p.DateCreation >= startDate)
                    .GroupBy(p => new { p.DateCreation.Year, p.DateCreation.Month })
                    .Select(g => new
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        Count = g.Count(),
                        TotalBudget = g.Sum(p => p.Budget)
                    })
                    .OrderBy(s => s.Year)
                    .ThenBy(s => s.Month)
                    .ToListAsync();

                // Statistiques par statut
                var statusStats = await _context.Projets
                    .GroupBy(p => p.Status)
                    .Select(g => new
                    {
                        Status = g.Key.ToString(),
                        Count = g.Count(),
                        TotalBudget = g.Sum(p => p.Budget)
                    })
                    .ToListAsync();

                // Top 5 des ingénieurs par nombre de projets
                var topIngenieurs = await _context.Projets
                    .Where(p => p.IngenieurId != null)
                    .GroupBy(p => p.Ingenieur!)
                    .Select(g => new
                    {
                        Nom = g.Key.Prenom + " " + g.Key.Nom,
                        Count = g.Count(),
                        TotalBudget = g.Sum(p => p.Budget)
                    })
                    .OrderByDescending(s => s.Count)
                    .Take(5)
                    .ToListAsync();

                ViewBag.MonthlyStats = monthlyStats;
                ViewBag.StatusStats = statusStats;
                ViewBag.TopIngenieurs = topIngenieurs;

                return View();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors du chargement des statistiques.");
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CleanOldLogs(int days = 90)
        {
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-days);
                var oldLogs = await _context.LogsAcces
                    .Where(l => l.DateTentative < cutoffDate)
                    .ToListAsync();

                _context.LogsAcces.RemoveRange(oldLogs);
                await _context.SaveChangesAsync();

                ShowSuccessMessage($"{oldLogs.Count} logs supprimés avec succès !");
                return RedirectToAction("Logs");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Erreur lors de la suppression des logs.");
                return RedirectToAction("Logs");
            }
        }
    }
}