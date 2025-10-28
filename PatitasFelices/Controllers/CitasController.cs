using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatitasFelices.API.Data;
using PatitasFelices.API.Models;

namespace PatitasFelices.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitasController : ControllerBase
    {
        private readonly VeterinariaDbContext _context;
        private readonly ILogger<CitasController> _logger;

        public CitasController(VeterinariaDbContext context, ILogger<CitasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<List<Cita>>> GetCitasByUsuario(int usuarioId)
        {
            try
            {
                _logger.LogInformation($"Obteniendo citas para usuario: {usuarioId}");

                var citas = await _context.Citas
                    .Where(c => c.UsuarioId == usuarioId)
                    .OrderByDescending(c => c.Fecha)
                    .ThenByDescending(c => c.Hora)
                    .ToListAsync();

                _logger.LogInformation($"Se encontraron {citas.Count} citas para usuario: {usuarioId}");
                return Ok(citas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener citas");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cita>> GetCita(int id)
        {
            try
            {
                var cita = await _context.Citas.FindAsync(id);
                if (cita == null)
                {
                    _logger.LogWarning($"Cita no encontrada: {id}");
                    return NotFound(new { message = "Cita no encontrada" });
                }

                return Ok(cita);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cita");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Cita>> CreateCita(Cita cita)
        {
            try
            {
                _logger.LogInformation($"Creando nueva cita para mascota: {cita.NombreMascota}");

                // Validar que el usuario existe
                var usuarioExists = await _context.Usuarios.AnyAsync(u => u.Id == cita.UsuarioId);
                if (!usuarioExists)
                {
                    _logger.LogWarning($"Usuario no encontrado al crear cita: {cita.UsuarioId}");
                    return BadRequest(new { message = "Usuario no válido" });
                }

                cita.FechaCreacion = DateTime.Now;
                _context.Citas.Add(cita);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Cita creada exitosamente ID: {cita.Id}");
                return CreatedAtAction(nameof(GetCita), new { id = cita.Id }, cita);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear cita");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCita(int id)
        {
            try
            {
                _logger.LogInformation($"Eliminando cita: {id}");

                var cita = await _context.Citas.FindAsync(id);
                if (cita == null)
                {
                    _logger.LogWarning($"Cita no encontrada para eliminar: {id}");
                    return NotFound(new { message = "Cita no encontrada" });
                }

                _context.Citas.Remove(cita);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Cita eliminada exitosamente: {id}");
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar cita");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }
    }
}