using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Patitas_felices.Models;
using Patitas_felices.Services;
using System.Threading.Tasks;

namespace Patitas_felices.Controllers
{
    public class HomeControlador : Controller
    {
        private readonly IApiService _apiService;

        public HomeControlador(IApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario")))
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var usuario = await _apiService.LoginAsync(model.NombreUsuario, model.Password);

                    if (usuario != null)
                    {
                        HttpContext.Session.SetString("Usuario", usuario.NombreUsuario);
                        HttpContext.Session.SetString("NombreCompleto", usuario.NombreCompleto);
                        HttpContext.Session.SetInt32("UsuarioId", usuario.Id);

                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.Error = "Usuario o contraseña incorrectos";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Error al conectar con el servicio. Intente nuevamente.";
                    Console.WriteLine($"Error en login: {ex.Message}");
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si el usuario existe
                    var usuarioExiste = await _apiService.CheckUserExistsAsync(model.NombreUsuario);
                    if (usuarioExiste)
                    {
                        ViewBag.Error = "El usuario ya existe";
                        return View(model);
                    }

                    // Crear nuevo usuario
                    var usuario = new Usuario
                    {
                        NombreUsuario = model.NombreUsuario,
                        Password = model.Password,
                        NombreCompleto = model.NombreCompleto,
                        FechaRegistro = DateTime.Now
                    };

                    var usuarioCreado = await _apiService.RegisterAsync(usuario);

                    if (usuarioCreado != null && usuarioCreado.Id > 0)
                    {
                        ViewBag.Success = "¡Registro exitoso! Ahora puedes iniciar sesión.";
                        return View();
                    }
                    else
                    {
                        ViewBag.Error = "Error en el registro. Intente nuevamente.";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Error al conectar con el servicio. Intente nuevamente.";
                    Console.WriteLine($"Error en registro: {ex.Message}");
                }
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private bool EstaLogueado()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario"));
        }
    }
}