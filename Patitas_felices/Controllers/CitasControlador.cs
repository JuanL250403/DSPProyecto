using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Patitas_felices.Models;
using Patitas_felices.Services;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Patitas_felices.Controllers
{
    public class CitasControlador : Controller
    {
        private readonly IApiService _apiService;

        public CitasControlador(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            if (!EstaLogueado())
                return RedirectToAction("Login", "HomeControlador");

            try
            {
                var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

                Console.WriteLine($"Buscando citas para UsuarioId: {usuarioId}");

                var misCitas = await _apiService.GetCitasAsync(usuarioId.Value);

                Console.WriteLine($"Citas encontradas: {misCitas?.Count ?? 0}");

                return View(misCitas ?? new List<Cita>());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener citas: {ex.Message}");
                TempData["Error"] = "Error al cargar las citas.";
                return View(new List<Cita>());
            }
        }

        [HttpGet]
        public IActionResult Formulario(string tipo)
        {
            if (!EstaLogueado())
                return RedirectToAction("Login", "HomeControlador");

            ViewBag.TipoCita = tipo ?? "Médica";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Formulario(Cita cita)
        {
            if (!EstaLogueado())
                return RedirectToAction("Login", "HomeControlador");

            Console.WriteLine($"Datos recibidos - Mascota: {cita.NombreMascota}, Tipo: {cita.TipoCita}");

            if (ModelState.IsValid)
            {
                try
                {
                    var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
                    if (usuarioId == null || usuarioId == 0)
                    {
                        TempData["Error"] = "Usuario no válido. Por favor, inicie sesión nuevamente.";
                        return RedirectToAction("Login", "HomeControlador");
                    }

                    var nuevaCita = new Cita
                    {
                        UsuarioId = usuarioId.Value,
                        TipoCita = cita.TipoCita,
                        Fecha = cita.Fecha,
                        Hora = cita.Hora,
                        NombreCompletoDueno = cita.NombreCompletoDueno,
                        Correo = cita.Correo,
                        Telefono = cita.Telefono,
                        TipoAnimal = cita.TipoAnimal,
                        NombreMascota = cita.NombreMascota,
                        Descripcion = cita.Descripcion,
                        FechaCreacion = DateTime.Now
                    };

                    Console.WriteLine($"Guardando cita - UsuarioId: {nuevaCita.UsuarioId}, Mascota: {nuevaCita.NombreMascota}");

                    var citaCreada = await _apiService.CreateCitaAsync(nuevaCita);

                    if (citaCreada != null && citaCreada.Id > 0)
                    {
                        TempData["Success"] = "¡Cita agendada exitosamente!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["Error"] = "No se pudo guardar la cita. Intente nuevamente.";
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERROR al guardar cita: {ex.Message}");
                    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                    TempData["Error"] = $"Error al agendar la cita: {ex.Message}";
                }
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Error de validación: {error.ErrorMessage}");
                }
                TempData["Error"] = "Por favor, corrige los errores en el formulario.";
            }

            ViewBag.TipoCita = cita.TipoCita;
            return View(cita);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!EstaLogueado())
                return RedirectToAction("Login", "HomeControlador");

            var cita = await _apiService.GetCitaByIdAsync(id);
            if (cita == null)
            {
                return NotFound();
            }

            return View(cita);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!EstaLogueado())
                return RedirectToAction("Login", "HomeControlador");

            try
            {
                var resultado = await _apiService.DeleteCitaAsync(id);
                if (resultado)
                {
                    TempData["Success"] = "Cita eliminada exitosamente";
                }
                else
                {
                    TempData["Error"] = "No se pudo eliminar la cita";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar la cita: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        private bool EstaLogueado()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario"));
        }
    }
}