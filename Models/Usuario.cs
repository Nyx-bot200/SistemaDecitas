using System.Data;

namespace SistemaDecitas.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;

        public bool EmailConfirmed { get; set; }
        public string? EmailConfirmationToken { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public string? PasswordResetToken { get; set; }
        public DateTime? ResetTokenExpiryTime { get; set; }

        public int RolId { get; set; }
        public Rol Rol { get; set; } = null!;
        public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
        public ICollection<Citas> Citas { get; set; } = new List<Citas>();
    }
}
