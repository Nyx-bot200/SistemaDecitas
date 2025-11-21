namespace SistemaDecitas.Models
{
    public class Mascota
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Especie { get; set; } = null!;
        public string? Raza { get; set; }
        public int DueñoId { get; set; }
        public Usuario Dueño { get; set; }
        public ICollection<Medicacion> Medicaciones { get; set; }
    }
}
