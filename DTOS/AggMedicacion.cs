namespace SistemaDecitas.DTOS
{
    public class AggMedicacion
    {
        public string Nombre { get; set; } = null!;
        public string Dosis { get; set; } = null!;
        public int MascotaId { get; set; }
        public required string Frecuencia { get; set; }
        public required string Duracion { get; set; }
    }
}
