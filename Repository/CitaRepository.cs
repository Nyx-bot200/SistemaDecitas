using SistemaDecitas.Data;
using SistemaDecitas.Models;
using Microsoft.EntityFrameworkCore;


namespace SistemaDecitas.Repository
{
    public class CitaRepository(AppDbContext context) : ICitasRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<Citas> AgregarAsync(Citas cita)
        {
            var entry = await _context.Citas.AddAsync(cita);
            return entry.Entity;
        }

        public async Task EliminarAsync(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita != null)
                _context.Citas.Remove(cita);
        }

        public async Task<List<Citas>> ObtenerTodasAsync()
        {
            return await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Dueño)
                .ToListAsync();
        }

        public async Task<Citas?> ObtenerPorIdAsync(int id)
        {
            return await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Dueño)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task ActualizarAsync(Citas cita)
        {
            _context.Citas.Update(cita);
            await GuardarAsync();
        }

        public async Task GuardarAsync() => await _context.SaveChangesAsync();
    }
}
