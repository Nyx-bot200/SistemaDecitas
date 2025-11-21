using SistemaDecitas.Data;
using SistemaDecitas.Models;
using Microsoft.EntityFrameworkCore;

namespace SistemaDecitas.Repository
{
    public class UserRepository(AppDbContext _context) : IUserRepository
    {
        public async Task<Usuario> AddAsync(Usuario user)
        {
            var entry = await _context.Usuarios.AddAsync(user);
            return entry.Entity;
        }

        public async Task<Usuario?> GetUserByEmail(string email)
        {
            return await _context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Usuario?> GetUserByUserName(string userName)
        {
            return await _context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Nombre == userName);
        }

        public bool ValidatePassWord(Usuario user, string passaWord)
        {
            return BCrypt.Net.BCrypt.EnhancedVerify(passaWord, user.Password);
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<Usuario?> GetUserByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

    }
}
