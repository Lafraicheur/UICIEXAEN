using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using UICIEXAMEN.Services;
using UICIEXAMEN.Models;
using System.Diagnostics;

namespace UICIEXAMEN.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProjetService? _projetService;

        public HomeController(ILogger<HomeController> logger, IProjetService? projetService = null)
        {
            _logger = logger;
            _projetService = projetService;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            // Si l'utilisateur est connecté, le rediriger vers le dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Dashboard");
            }

            // Afficher la page d'accueil publique pour les utilisateurs non connectés
            ViewBag.Title = "E-Housing - Gestion de Projets Immobiliers";
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                // Vérifier que le service est disponible
                if (_projetService == null)
                {
                    _logger.LogError("ProjetService n'est pas disponible");
                    ShowErrorMessage("Service temporairement indisponible.");
                    return View("Error");
                }

                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                if (userId == 0)
                {
                    _logger.LogWarning("Impossible de récupérer l'ID utilisateur pour l'utilisateur authentifié");
                    return RedirectToAction("Logout", "Account");
                }

                var dashboardData = await _projetService.GetDashboardDataAsync(userId, userRole);

                ViewBag.UserName = GetCurrentUserName();
                ViewBag.UserRole = userRole.ToString();

                return View(dashboardData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du chargement du dashboard pour l'utilisateur {UserId}", GetCurrentUserId());
                ShowErrorMessage("Erreur lors du chargement du dashboard.");

                // Retourner vers la page d'accueil au lieu du dashboard en cas d'erreur
                return RedirectToAction("Index");
            }
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Authorize]
        public async Task<IActionResult> Notifications()
        {
            try
            {
                // Vérifier que le service est disponible
                if (_projetService == null)
                {
                    return Json(new { notifications = new object[0], count = 0 });
                }

                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                if (userId == 0)
                {
                    return Json(new { notifications = new object[0], count = 0 });
                }

                var dashboardData = await _projetService.GetDashboardDataAsync(userId, userRole);

                return Json(new
                {
                    notifications = dashboardData.Notifications,
                    count = dashboardData.Notifications.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du chargement des notifications");
                return Json(new { notifications = new object[0], count = 0 });
            }
        }
    }
}