using SistemaDecitas.Models;
using SistemaDecitas.Repository; 

namespace SistemaDecitas.Services
{
    public class CitaService : ICitasServices
    {
        private readonly ICitasRepository _repositorio;

        public CitaService(ICitasRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<Citas> AgregarAsync(Citas cita)
        {
            return await _repositorio.AgregarAsync(cita);
        }
      
        public async Task EliminarAsync(int id, string rol)
        {
            if (rol != "Admin")
                throw new UnauthorizedAccessException("No tienes permiso para eliminar citas");

            await _repositorio.EliminarAsync(id);
            await _repositorio.GuardarAsync();
        }

        public async Task<List<Citas>> ObtenerTodasAsync(string? usuarioEmail = null)
        {
            var citas = await _repositorio.ObtenerTodasAsync();
            if (!string.IsNullOrEmpty(usuarioEmail))
                citas = citas.Where(c => c.Dueño.Email == usuarioEmail).ToList();

            return citas;
        }

        public async Task<Citas?> ObtenerPorIdAsync(int id)
        {
            return await _repositorio.ObtenerPorIdAsync(id);
        }

        public async Task ActualizarAsync(Citas cita, string rol, string usuarioEmail)
        {
            if (rol != "Admin")
                throw new UnauthorizedAccessException("No tienes permiso para modificar citas");

            await _repositorio.ActualizarAsync(cita);
        }
    }
}
