namespace SistemaDecitas.DTOS
{
    public class ActualizarCitaDTO
    {
        public DateTime NuevaFechaHora { get; set; }    
        public int CitaId { get; set; }
        public int Idmascota { get; set; }
        public int Iddueño { get; set; }
    }
}
