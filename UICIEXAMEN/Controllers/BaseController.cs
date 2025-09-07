// Controllers/BaseController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UICIEXAMEN.Data;
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Controllers
{
    [Authorize]
    public class BaseController : Controller
    {
        protected int GetCurrentUserId()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }
            }
            catch
            {
                // En cas d'erreur, retourner 0
            }
            return 0;
        }

        protected UserRole GetCurrentUserRole()
        {
            var roleClaim = User.FindFirst("Role")?.Value;
            return Enum.TryParse<UserRole>(roleClaim, out var role) ? role : UserRole.Client;
        }

        protected string GetCurrentUserName()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value ?? "Utilisateur";
        }

        protected string GetCurrentUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value ?? "";
        }

        protected void ShowSuccessMessage(string message)
        {
            TempData["SuccessMessage"] = message;
        }

        protected void ShowErrorMessage(string message)
        {
            TempData["ErrorMessage"] = message;
        }

        protected void ShowWarningMessage(string message)
        {
            TempData["WarningMessage"] = message;
        }

        protected void ShowInfoMessage(string message)
        {
            TempData["InfoMessage"] = message;
        }

        protected string GetClientIP()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        protected string GetUserAgent()
        {
            return HttpContext.Request.Headers["User-Agent"].ToString();
        }

        protected readonly EHousingContext _context;

    }
}