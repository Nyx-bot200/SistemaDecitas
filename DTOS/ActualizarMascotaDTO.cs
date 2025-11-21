using System.ComponentModel.DataAnnotations;

namespace SistemaDecitas.DTOS
{
    public class ActualizarMascotaDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50, ErrorMessage = "El Nombre no puede tener más de 50 caracteres")]
        [MinLength(4, ErrorMessage = "El Nombre debe tener al menos 4 caracteres")]
        [Display(Name = "Nombre de la Mascota", Prompt = "Ingrese el nombre")]
        public string Nombre { get; set; } = null!; [Required(ErrorMessage = "La especie es obligatoria")]
        [MaxLength(20, ErrorMessage = "El nombre de la especie no puede tener más de 20 caracteres")]
        [MinLength(4, ErrorMessage = "El nombre de la especie debe tener al menos 4 caracteres")]
        [Display(Name = "nombre de la especie", Prompt = "Ingrese la especie")]
        public string Especie { get; set; } = null!;
        [MaxLength(15, ErrorMessage = "El nombre de la raza no puede tener más de 15 caracteres")]
        public string? Raza { get; set; }
    }
}
