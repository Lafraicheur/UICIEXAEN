// Services/IProjetService.cs
using UICIEXAMEN.Models;
using UICIEXAMEN.Models.ViewModels;

namespace UICIEXAMEN.Services
{
    public interface IProjetService
    {
        Task<List<Projet>> GetAllAsync();
        Task<List<Projet>> GetByUserAsync(int userId, UserRole role);
        Task<Projet?> GetByIdAsync(int id);
        Task<Projet?> GetByIdWithDetailsAsync(int id);
        Task<bool> CreateAsync(Projet projet, int userId);
        Task<bool> UpdateAsync(Projet projet, int userId);
        Task<bool> DeleteAsync(int id, int userId);
        Task<List<EtapeProjet>> GetEtapesAsync(int projetId);
        Task<bool> AddEtapeAsync(EtapeProjet etape, int userId);
        Task<bool> UpdateEtapeAsync(EtapeProjet etape, int userId);
        Task<bool> UpdateEtapeStatusAsync(int etapeId, StatusEtape status, int userId);
        Task<List<Projet>> GetProjetsEnRetardAsync();
        Task<DashboardViewModel> GetDashboardDataAsync(int userId, UserRole role);
    }
}