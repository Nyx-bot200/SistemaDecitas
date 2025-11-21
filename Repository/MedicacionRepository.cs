using Microsoft.EntityFrameworkCore;
using SistemaDecitas.Data;
using SistemaDecitas.Models;

namespace SistemaDecitas.Repository
{
    public class MedicacionRepository(AppDbContext context) : IMedicacionRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<Medicacion> AgregarAsync(Medicacion medicacion)
        {
            var entry = await _context.Medicaciones.AddAsync(medicacion);
            return entry.Entity;
        }

        public async Task EliminarAsync(int id)
        {
            var medicacion = await _context.Medicaciones.FindAsync(id);
            if (medicacion != null)
                _context.Medicaciones.Remove(medicacion);
        }

        public async Task<List<Medicacion>> ObtenerTodasAsync()
        {
            return await _context.Medicaciones.Include(m => m.Mascota).ToListAsync();
        }

        public async Task<Medicacion?> ObtenerPorIdAsync(int id)
        {
            return await _context.Medicaciones.Include(m => m.Mascota)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task ActualizarAsync(Medicacion medicacion)
        {
            _context.Medicaciones.Update(medicacion);
            await GuardarAsync();
        }

        public async Task GuardarAsync() => await _context.SaveChangesAsync();
    }
}
