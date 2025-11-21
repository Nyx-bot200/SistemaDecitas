namespace SistemaDecitas.Models
{
    public class Citas
    {
        public int Id { get; set; }
        public int MascotaId { get; set; }
        public Mascota Mascota { get; set; }
        public int DueñoId { get; set; }
        public Usuario Dueño { get; set; }
        public string Veterinario { get; set; } = null!;
        public DateTime FechaHora { get; set; }
        public bool Completada { get; set; } = false;
    }
}
