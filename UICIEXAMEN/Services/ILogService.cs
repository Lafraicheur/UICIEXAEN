// Services/ILogService.cs
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Services
{
    public interface ILogService
    {
        Task LogActionAsync(int projetId, int userId, TypeAction action, string description, string? ancienneValeur = null, string? nouvelleValeur = null);
        Task<List<JournalProjet>> GetProjectHistoryAsync(int projetId);
    }
}