using SistemaDecitas.Models;
namespace SistemaDecitas.Repository
{
    public interface IUserRepository
    {
        Task<Usuario?> GetUserByUserName(string userName);
        Task<Usuario?> GetUserByEmail(string email);
        Task<Usuario> AddAsync(Usuario user);
        bool ValidatePassWord(Usuario user, string passWord);
        Task SaveAsync();
        Task<Usuario?> GetUserByRefreshTokenAsync(string refreshToken);
    }
}
