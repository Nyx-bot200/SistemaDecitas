using System.ComponentModel.DataAnnotations;

namespace SistemaDecitas.DTOS
{
    public class AggMascotaDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50, ErrorMessage = "El Nombre no puede tener más de 50 caracteres")]
        [MinLength(4, ErrorMessage = "El Nombre debe tener al menos 4 caracteres")]
        [Display(Name = "Nombre de la Mascota", Prompt = "Ingrese el nombre")]
        public string Nombre { get; set; } = null!;
        [Required(ErrorMessage = "La especie es obligatoria")]
        [MaxLength(30, ErrorMessage = "La Especie no puede tener más de 30 caracteres")]
        [MinLength(3, ErrorMessage = "La Especie debe tener al menos 3 caracteres")]
        [Display(Name = "Especie de la Mascota", Prompt = "Ingrese la especie")]
        public string Especie { get; set; } = null!;
        [MaxLength(30, ErrorMessage = "La Raza no puede tener más de 30 caracteres")]
        [MinLength(3, ErrorMessage = "La Raza debe tener al menos 3 caracteres")]
        [Display(Name = "raza de la Mascota", Prompt = "Ingrese la Raza")]
        public string? Raza { get; set; }
        public int DueñoId { get; set; }
    }
}
