// Controllers/AccountController.cs
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UICIEXAMEN.Models;
using UICIEXAMEN.Models.ViewModels;
using UICIEXAMEN.Services;

namespace UICIEXAMEN.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly ISecurityService _securityService;

        public AccountController(IUserService userService, ISecurityService securityService)
        {
            _userService = userService;
            _securityService = securityService;
        }

        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            // Si déjà connecté, rediriger
            if (User.Identity?.IsAuthenticated == true)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Dashboard", "Home");
            }

            // Nettoyer l'URL de retour pour éviter les boucles
            if (!string.IsNullOrEmpty(returnUrl))
            {
                if (returnUrl.Contains("/Account/Login") || returnUrl == "/")
                {
                    returnUrl = null;
                }
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [AllowAnonymous]
        public IActionResult Register()
        {
            // Si déjà connecté, rediriger vers le dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Dashboard", "Home");
            }

            return View();
        }

        [AllowAnonymous]
        public IActionResult TestAuth()
        {
            var isAuth = User.Identity?.IsAuthenticated ?? false;
            var userName = User.Identity?.Name ?? "Aucun";
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Aucun";

            return Json(new
            {
                IsAuthenticated = isAuth,
                UserName = userName,
                UserId = userId,
                ClaimsCount = User.Claims.Count(),
                RequestPath = Request.Path
            });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Nettoyer les entrées
            model.Email = _securityService.SanitizeInput(model.Email);

            var user = await _userService.AuthenticateAsync(model.Email, model.MotDePasse);
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();

            if (user != null)
            {
                // Créer les claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, $"{user.Prenom} {user.Nom}"),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim("Role", user.Role.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.SeSouvenirDeMoi,
                    ExpiresUtc = model.SeSouvenirDeMoi ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(8)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal, authProperties);

                // Log de connexion réussie
                await _securityService.LogAccessAttemptAsync(model.Email, ip, userAgent, true);

                // Stocker des informations en session
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("UserRole", user.Role.ToString());

                TempData["SuccessMessage"] = $"Bienvenue {user.Prenom} !";

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                return RedirectToAction("Dashboard", "Home");
            }
            else
            {
                // Log de connexion échouée
                await _securityService.LogAccessAttemptAsync(model.Email, ip, userAgent, false, "Email ou mot de passe incorrect");

                ModelState.AddModelError("", "Email ou mot de passe incorrect.");
                TempData["ErrorMessage"] = "Échec de la connexion. Vérifiez vos identifiants.";
                return View(model);
            }
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Nettoyer les entrées
            model.Email = _securityService.SanitizeInput(model.Email);
            model.Nom = _securityService.SanitizeInput(model.Nom);
            model.Prenom = _securityService.SanitizeInput(model.Prenom);
            model.Telephone = _securityService.SanitizeInput(model.Telephone ?? "");

            var user = new User
            {
                Nom = model.Nom,
                Prenom = model.Prenom,
                Email = model.Email,
                Telephone = model.Telephone,
                MotDePasse = model.MotDePasse, // Sera hashé dans le service
                Role = model.Role,
                DateCreation = DateTime.Now,
                EstActif = true
            };

            if (await _userService.CreateUserAsync(user))
            {
                TempData["SuccessMessage"] = "Compte créé avec succès ! Vous pouvez maintenant vous connecter.";
                return RedirectToAction("Login");
            }
            else
            {
                ModelState.AddModelError("", "Une erreur s'est produite lors de la création du compte. L'email existe peut-être déjà.");
                TempData["ErrorMessage"] = "Impossible de créer le compte.";
                return View(model);
            }
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = GetCurrentUserId();
            var success = await _userService.ChangePasswordAsync(userId, model.AncienMotDePasse, model.NouveauMotDePasse);

            if (success)
            {
                TempData["SuccessMessage"] = "Mot de passe modifié avec succès !";
                return RedirectToAction("Dashboard", "Home");
            }
            else
            {
                ModelState.AddModelError("", "L'ancien mot de passe est incorrect.");
                TempData["ErrorMessage"] = "Échec de la modification du mot de passe.";
                return View(model);
            }
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            // Nettoyer la session
            HttpContext.Session.Clear();

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            TempData["InfoMessage"] = "Vous avez été déconnecté avec succès.";
            return RedirectToAction("Login");
        }

        [Authorize]
        public IActionResult AccessDenied()
        {
            ViewBag.Message = "Vous n'avez pas l'autorisation d'accéder à cette ressource.";
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var userId = GetCurrentUserId();
            var user = await _userService.GetByIdAsync(userId);

            if (user == null)
            {
                return RedirectToAction("Logout");
            }

            return View(user);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(User model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = GetCurrentUserId();
            var existingUser = await _userService.GetByIdAsync(userId);

            if (existingUser == null)
            {
                return RedirectToAction("Logout");
            }

            // Mettre à jour seulement les champs autorisés
            existingUser.Nom = _securityService.SanitizeInput(model.Nom);
            existingUser.Prenom = _securityService.SanitizeInput(model.Prenom);
            existingUser.Telephone = _securityService.SanitizeInput(model.Telephone ?? "");

            if (await _userService.UpdateUserAsync(existingUser))
            {
                TempData["SuccessMessage"] = "Profil mis à jour avec succès !";
            }
            else
            {
                TempData["ErrorMessage"] = "Erreur lors de la mise à jour du profil.";
            }

            return View(existingUser);
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }
    }
}