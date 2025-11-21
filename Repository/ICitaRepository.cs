using SistemaDecitas.Models;

namespace SistemaDecitas.Repository
{
        public interface ICitasRepository
        {
        Task<List<Citas>> ObtenerTodasAsync();
        Task<Citas?> ObtenerPorIdAsync(int id);
        Task<Citas> AgregarAsync(Citas cita);
        Task ActualizarAsync(Citas cita);
        Task EliminarAsync(int id);
        Task GuardarAsync();
        }
    }

