namespace SistemaDecitas.Models
{
    public class Medicacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Dosis { get; set; } = null!;
        public string? Notas { get; set; }
        public int MascotaId { get; set; }
        public string Frecuencia { get; set; } = null!;
        public Mascota Mascota { get; set; } = null!;
    }
}
