using System.ComponentModel.DataAnnotations;

namespace SistemaDecitas.Models
{
<<<<<<< HEAD
    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public ICollection<Usuario> Usuarios { get; set; }
=======
    public class rol
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public ICollection<User> Users { get; set; }
>>>>>>> dfdb5cf8fb2cdd347578bbb7ee2a53bd3a93d57a
    }
}
