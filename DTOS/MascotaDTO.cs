namespace SistemaDecitas.DTOS
{
    public class MascotaDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Especie { get; set; } = null!;
        public string? Raza { get; set; }
        public int DueñoId { get; set; }
        public string DueñoNombre { get; set; } = null!;

        public ICollection<MedicacionDTO> Medicaciones { get; set; } = new List<MedicacionDTO>();
    }
}
