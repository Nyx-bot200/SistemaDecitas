namespace SistemaDecitas.DTOS
{
    public class CitasDTO
    {
        public int Id { get; set; }

        public int MascotaId { get; set; }
        public string NombreMascota { get; set; } = null!; // Para mostrar en la tabla

        public int DueñoId { get; set; }
        public string NombreDueño { get; set; } = null!; // Para mostrar en la tabla

        public string Veterinario { get; set; } = null!;
        public DateTime FechaHora { get; set; }
        public bool Completada { get; set; } = false;
    }
}
