using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaDecitas.DTOS;
using SistemaDecitas.Service;
using SistemaDecitas.Services;

namespace SistemaDecitas.Controllers
{
    [Authorize]
    public class CitasController(ICitasServices citasServices): Controller
    {
        private readonly ICitasServices _citasService;

      
        public async Task<IActionResult> Index()
        {
            var citas = await _citasService.ObtenerTodasAsync();
            return View(citas);
        }

        public async Task<IActionResult> Detalles(int id)
        {
            var cita = await _citasService.ObtenerPorIdAsync(id);
            if (cita == null) return NotFound();
            return View(cita);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Crear() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Crear(CitasDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);
            await _citasService.CrearAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Editar(int id)
        {
            var cita = await _citasService.ObtenerPorIdAsync(id);
            if (cita == null) return NotFound();
            return View(cita);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Editar(int id, CitasDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);
            await _citasService.ActualizarAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _citasService.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
