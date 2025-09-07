// Services/IUserService.cs
using UICIEXAMEN.Models;

namespace UICIEXAMEN.Services
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string email, string motDePasse);
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<bool> CreateUserAsync(User user);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> ChangePasswordAsync(int userId, string ancienMotDePasse, string nouveauMotDePasse);
        Task<List<User>> GetUsersByRoleAsync(UserRole role);
    }
}