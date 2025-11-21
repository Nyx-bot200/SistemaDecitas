using NuGet.Protocol.Core.Types;
using SistemaDecitas.Models;
using SistemaDecitas.Repository;

namespace SistemaDecitas.Services
{
    public class MedicacionServices(IMedicacionRepository repositorio) : IMedicacionServices
    {
        private readonly IMedicacionRepository _repositorio = repositorio;

        public async Task<Medicacion> AgregarAsync(Medicacion medicacion)
        {
            return await _repositorio.AgregarAsync(medicacion);
        }

        public async Task EliminarAsync(int id, string rol)
        {
            if (rol != "Admin")
                throw new UnauthorizedAccessException("No tienes permiso para eliminar medicaciones");

            await _repositorio.EliminarAsync(id);
            await _repositorio.GuardarAsync();
        }

        public async Task<List<Medicacion>> ObtenerTodasAsync(string? usuarioEmail = null)
        {
            var meds = await _repositorio.ObtenerTodasAsync();
            if (!string.IsNullOrEmpty(usuarioEmail))
                meds = meds.Where(m => m.Mascota.Dueño.Email == usuarioEmail).ToList();

            return meds;
        }

        public async Task<Medicacion?> ObtenerPorIdAsync(int id)
        {
            return await _repositorio.ObtenerPorIdAsync(id);
        }

        public async Task ActualizarAsync(Medicacion medicacion, string rol)
        {
            if (rol != "Admin")
                throw new UnauthorizedAccessException("No tienes permiso para modificar medicaciones");

            await _repositorio.ActualizarAsync(medicacion);
        }
    }
}
