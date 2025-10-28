using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatitasFelices.API.Data;
using PatitasFelices.API.Models;

namespace PatitasFelices.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly VeterinariaDbContext _context;
        private readonly ILogger<UsuariosController> _logger;

        public UsuariosController(VeterinariaDbContext context, ILogger<UsuariosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<ActionResult<Usuario>> Login(LoginRequest request)
        {
            try
            {
                _logger.LogInformation($"Intento de login para usuario: {request.NombreUsuario}");

                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.NombreUsuario == request.NombreUsuario &&
                                           u.Password == request.Password);

                if (usuario == null)
                {
                    _logger.LogWarning($"Login fallido para usuario: {request.NombreUsuario}");
                    return Unauthorized(new { message = "Credenciales inválidas" });
                }

                _logger.LogInformation($"Login exitoso para usuario: {usuario.NombreUsuario}");
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error durante el login");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<Usuario>> Register(Usuario usuario)
        {
            try
            {
                _logger.LogInformation($"Intento de registro para usuario: {usuario.NombreUsuario}");

                // Verificar si el usuario ya existe
                if (await _context.Usuarios.AnyAsync(u => u.NombreUsuario == usuario.NombreUsuario))
                {
                    _logger.LogWarning($"Usuario ya existe: {usuario.NombreUsuario}");
                    return BadRequest(new { message = "El usuario ya existe" });
                }

                usuario.FechaRegistro = DateTime.Now;
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Usuario registrado exitosamente: {usuario.NombreUsuario}");
                return Ok(usuario); // Cambié de CreatedAtAction a Ok para simplificar
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error durante el registro");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpGet("exists/{nombreUsuario}")]
        public async Task<ActionResult<bool>> UserExists(string nombreUsuario)
        {
            try
            {
                var exists = await _context.Usuarios.AnyAsync(u => u.NombreUsuario == nombreUsuario);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar existencia de usuario");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }
    }

    public class LoginRequest
    {
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
    }
}