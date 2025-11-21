namespace SistemaDecitas.DTOS
{
    public class MedicacionDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Dosis { get; set; } = null!;
        public int MascotaId { get; set; }
        public string MascotaNombre { get; set; } = null!;
        public string Frecuencia { get; set; } = null!;
        
    }
}
