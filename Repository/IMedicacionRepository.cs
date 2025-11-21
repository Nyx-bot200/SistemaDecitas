using SistemaDecitas.Models;

namespace SistemaDecitas.Repository
{
    public interface IMedicacionRepository
    {
        Task<List<Medicacion>> ObtenerTodasAsync();
        Task<Medicacion?> ObtenerPorIdAsync(int id);
        Task<Medicacion> AgregarAsync(Medicacion medicacion);
        Task ActualizarAsync(Medicacion medicacion);
        Task EliminarAsync(int id);
        Task GuardarAsync();
    }
}
