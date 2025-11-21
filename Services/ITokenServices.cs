using SistemaDecitas.Models;
namespace SistemaDecitas.Services
{
    public interface ITokenServices
    {
        string GenerateAccessToken(Usuario user);
        string GenerateRefreshToken();
        string GeneratePasswordResetToken();
    }
}
