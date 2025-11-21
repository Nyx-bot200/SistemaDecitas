using SistemaDecitas.Models;

namespace SistemaDecitas.Services
{
    public interface IMedicacionServices
    {
        Task<List<Medicacion>> ObtenerTodasAsync(string? usuarioEmail = null);
        Task<Medicacion?> ObtenerPorIdAsync(int id);
        Task<Medicacion> AgregarAsync(Medicacion medicacion);
        Task ActualizarAsync(Medicacion medicacion, string rol);
        Task EliminarAsync(int id, string rol);
    }
}
