using Microsoft.EntityFrameworkCore;
using SistemaDecitas.Data;
using SistemaDecitas.DTOS;
using SistemaDecitas.Models;
using SistemaDecitas.Services;

namespace SistemaDecitas.Service
{
    public class MascotaService : IMascotaServices
    {
        private readonly AppDbContext _context;

        public MascotaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MascotaDTO>> ObtenerTodasAsync()
        {
            return await _context.Mascotas
                .Include(m => m.Medicaciones)
                .Include(m => m.Dueño)
                .Select(m => new MascotaDTO
                {
                    Id = m.Id,
                    Nombre = m.Nombre,
                    Especie = m.Especie,
                    Raza = m.Raza,
                    DueñoId = m.DueñoId,
                    DueñoNombre = m.Dueño!.Nombre,
                    Medicaciones = m.Medicaciones.Select(med => new MedicacionDTO
                    {
                        Id = med.Id,
                        Nombre = med.Nombre,
                        Dosis = med.Dosis,
                        Frecuencia = med.Frecuencia
                    }).ToList()
                }).ToListAsync();
        }

        public async Task<MascotaDTO?> ObtenerPorIdAsync(int id)
        {
            var m = await _context.Mascotas
                .Include(x => x.Medicaciones)
                .Include(x => x.Dueño)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (m == null) return null;

            return new MascotaDTO
            {
                Id = m.Id,
                Nombre = m.Nombre,
                Especie = m.Especie,
                Raza = m.Raza,
                DueñoId = m.DueñoId,
                DueñoNombre = m.Dueño!.Nombre,
                Medicaciones = m.Medicaciones.Select(med => new MedicacionDTO
                {
                    Id = med.Id,
                    Nombre = med.Nombre,
                    Dosis = med.Dosis,
                    Frecuencia = med.Frecuencia
                }).ToList()
            };
        }

        public async Task<MascotaDTO> CrearAsync(AggMascotaDTO dto)
        {
            var mascota = new Mascota
            {
                Nombre = dto.Nombre,
                Especie = dto.Especie,
                Raza = dto.Raza,
                DueñoId = dto.DueñoId
            };

            _context.Mascotas.Add(mascota);
            await _context.SaveChangesAsync();

            return new MascotaDTO
            {
                Id = mascota.Id,
                Nombre = mascota.Nombre,
                Especie = mascota.Especie,
                Raza = mascota.Raza,
                DueñoId = mascota.DueñoId
            };
        }

        public async Task<bool> ActualizarAsync(int id, ActualizarMascotaDTO dto)
        {
            var mascota = await _context.Mascotas.FindAsync(id);
            if (mascota == null) return false;

            mascota.Nombre = dto.Nombre;
            mascota.Especie = dto.Especie;
            mascota.Raza = dto.Raza;
            // No se actualiza DueñoId para mantener integridad, si quieres se puede agregar

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var mascota = await _context.Mascotas.FindAsync(id);
            if (mascota == null) return false;

            _context.Mascotas.Remove(mascota);
            await _context.SaveChangesAsync();
            return true;
        }

       
    }
}
