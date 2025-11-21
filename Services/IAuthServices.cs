using SistemaDecitas.DTOS;
public interface IAuthServices
{
    Task<(bool Success, string? ErrorMessage)> RegisterAsync(RegisterRequestDTO dto);
    Task<(bool Success, LoginResponseDTO? Result, string? ErrorMessage)> LoginAsync(LoginRequestDTO dto);
    Task<bool> ConfirmEmailAsync(string email, string token);
    Task<bool> SendResetPasswordLinkAsync(string email);
    Task<bool> ResetPasswordAsync(ResetPasswordRequestDTO dto);
    Task<bool> ResendConfirmationEmailAsync(string email);
    Task<bool> ChangePasswordAsync(string username, ChangePasswordDTO dto);
    Task<LoginResponseDTO?> RefreshAccessTokenAsync(string refreshToken);
}

