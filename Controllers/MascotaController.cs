
    using SistemaDecitas.DTOS;
    using SistemaDecitas.Services;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
   

    namespace SistemaDecitas.Controllers
    {
        [Authorize]
        public class MascotasController(IMascotaServices _mascotaService) : Controller
        {
            private readonly IMascotaServices _mascotaService;
            public async Task<IActionResult> Index()
            {
                var mascotas = await _mascotaService.ObtenerTodasAsync();
                return View(mascotas);
            }

            // GET: Mascotas/Detalles/5
            public async Task<IActionResult> Detalles(int id)
            {
                var mascota = await _mascotaService.ObtenerPorIdAsync(id);
                if (mascota == null) return NotFound();
                return View(mascota);
            }

            [Authorize(Roles = "Admin")]
            public IActionResult Crear() => View();

            [HttpPost]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Crear(AggMascotaDTO dto)
            {
                if (!ModelState.IsValid) return View(dto);
                await _mascotaService.CrearAsync(dto);
                return RedirectToAction(nameof(Index));
            }

            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Editar(int id)
            {
                var mascota = await _mascotaService.ObtenerPorIdAsync(id);
                if (mascota == null) return NotFound();
                return View(mascota);
            }

            [HttpPost]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Editar(int id, ActualizarMascotaDTO dto)
            {
                if (!ModelState.IsValid) return View(dto);
                await _mascotaService.ActualizarAsync(id, dto);
                return RedirectToAction(nameof(Index));
            }

            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Eliminar(int id)
            {
                await _mascotaService.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
        }
    }


