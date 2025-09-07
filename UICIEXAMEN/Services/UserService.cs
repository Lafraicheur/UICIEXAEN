// Services/UserService.cs
using Microsoft.EntityFrameworkCore;
using UICIEXAMEN.Data;
using UICIEXAMEN.Models;
using UICIEXAMEN.Services;

namespace UICIEXAMEN.Services
{
    public class UserService : IUserService
    {
        private readonly EHousingContext _context;
        private readonly ILogService _logService;

        public UserService(EHousingContext context, ILogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public async Task<User?> AuthenticateAsync(string email, string motDePasse)
        {
            var user = await GetByEmailAsync(email);

            if (user != null && user.EstActif && BCrypt.Net.BCrypt.Verify(motDePasse, user.MotDePasse))
            {
                return user;
            }

            return null;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> CreateUserAsync(User user)
        {
            try
            {
                // Vérifier si l'email existe déjà
                if (await GetByEmailAsync(user.Email) != null)
                    return false;

                // Hasher le mot de passe
                user.MotDePasse = BCrypt.Net.BCrypt.HashPassword(user.MotDePasse);
                user.DateCreation = DateTime.Now;

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ChangePasswordAsync(int userId, string ancienMotDePasse, string nouveauMotDePasse)
        {
            var user = await GetByIdAsync(userId);
            if (user == null || !BCrypt.Net.BCrypt.Verify(ancienMotDePasse, user.MotDePasse))
                return false;

            user.MotDePasse = BCrypt.Net.BCrypt.HashPassword(nouveauMotDePasse);
            return await UpdateUserAsync(user);
        }

        public async Task<List<User>> GetUsersByRoleAsync(UserRole role)
        {
            return await _context.Users
                .Where(u => u.Role == role && u.EstActif)
                .ToListAsync();
        }
    }
}