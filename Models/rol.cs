using System.ComponentModel.DataAnnotations;

namespace SistemaDecitas.Models
{
    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public ICollection<Usuario> Usuarios { get; set; }
    }
}
