using SistemaDecitas.Models;

namespace SistemaDecitas.Services
{
    public interface ICitasServices
    {
        Task<List<Citas>> ObtenerTodasAsync(string? usuarioEmail = null);
        Task<Citas?> ObtenerPorIdAsync(int id);
        Task<Citas> AgregarAsync(Citas citas);
        Task ActualizarAsync(Citas citas, string rol, string usuarioEmail);
        Task EliminarAsync(int id, string rol);
    }
}
