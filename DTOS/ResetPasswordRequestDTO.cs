namespace SistemaDecitas.DTOS
{
    public class ResetPasswordRequestDTO
    {
        public string Email { get; set; } = null!;
        public string Token { get; set; } = null!;
        public string NewPassword { get; set; } = null!;

    }
}
