// Services/LogService.cs
using Microsoft.EntityFrameworkCore;
using UICIEXAMEN.Data;
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Services
{
    public class LogService : ILogService
    {
        private readonly EHousingContext _context;

        public LogService(EHousingContext context)
        {
            _context = context;
        }

        public async Task LogActionAsync(int projetId, int userId, TypeAction action, string description, string? ancienneValeur = null, string? nouvelleValeur = null)
        {
            try
            {
                var journal = new JournalProjet
                {
                    ProjetId = projetId,
                    UserId = userId,
                    Action = action,
                    Description = description,
                    AncienneValeur = ancienneValeur,
                    NouvelleValeur = nouvelleValeur,
                    DateAction = DateTime.Now
                };

                _context.JournalProjets.Add(journal);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Log silencieux
            }
        }

        public async Task<List<JournalProjet>> GetProjectHistoryAsync(int projetId)
        {
            return await _context.JournalProjets
                .Include(j => j.User)
                .Where(j => j.ProjetId == projetId)
                .OrderByDescending(j => j.DateAction)
                .ToListAsync();
        }
    }
}