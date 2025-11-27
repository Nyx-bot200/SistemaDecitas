namespace SistemaDecitas.Models
{
<<<<<<< HEAD
    public class Mascota
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Especie { get; set; } = null!;
        public string? Raza { get; set; }
        public int DueñoId { get; set; }
        public Usuario Dueño { get; set; }
        public ICollection<Medicacion> Medicaciones { get; set; }
=======
    public class mascotas
    {
        public int IdMascota { get; set; }
        public string Nombre { get; set; }
        public string Raza { get; set; }
        public int Edad { get; set; }
        public int IdUsuario { get; set; }
        public ICollection<User> Users { get; set; }
        //Aun faltan algunas Entidades
>>>>>>> dfdb5cf8fb2cdd347578bbb7ee2a53bd3a93d57a
    }
}
