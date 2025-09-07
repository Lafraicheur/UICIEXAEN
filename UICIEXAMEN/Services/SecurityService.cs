// Services/SecurityService.cs
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using UICIEXAMEN.Data;
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Services
{
    public class SecurityService : ISecurityService
    {
        private readonly EHousingContext _context;
        private static readonly string[] DangerousPatterns = {
            @"<script\b[^<]*(?:(?!<\/script>)<[^<]*)*<\/script>",
            @"javascript:",
            @"vbscript:",
            @"onload=",
            @"onerror=",
            @"onclick=",
            @"<iframe",
            @"<object",
            @"<embed"
        };

        public SecurityService(EHousingContext context)
        {
            _context = context;
        }

        public string SanitizeInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Supprime les scripts malveillants
            foreach (var pattern in DangerousPatterns)
            {
                input = Regex.Replace(input, pattern, "", RegexOptions.IgnoreCase);
            }

            // Encode les caractères HTML
            return System.Net.WebUtility.HtmlEncode(input);
        }

        public bool IsValidFileType(string fileName, string[] allowedTypes)
        {
            var extension = Path.GetExtension(fileName)?.ToLower();
            return allowedTypes.Contains(extension);
        }

        public bool IsSecureFileName(string fileName)
        {
            // Vérifie que le nom de fichier ne contient pas de caractères dangereux
            var invalidChars = Path.GetInvalidFileNameChars();
            var dangerousPatterns = new[] { "..", "\\", "/" };

            return !fileName.Any(c => invalidChars.Contains(c)) &&
                   !dangerousPatterns.Any(pattern => fileName.Contains(pattern));
        }

        public async Task LogAccessAttemptAsync(string? email, string ip, string userAgent, bool success, string? reason = null)
        {
            try
            {
                User? user = null;
                if (!string.IsNullOrEmpty(email))
                {
                    user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
                }

                var log = new LogAcces
                {
                    UserId = user?.Id,
                    EmailTentative = email,
                    AdresseIP = ip,
                    UserAgent = userAgent,
                    DateTentative = DateTime.Now,
                    Succes = success,
                    RaisonEchec = reason
                };

                _context.LogsAcces.Add(log);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Log silencieux en cas d'erreur
            }
        }
    }
}