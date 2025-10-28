using System.Text;
using System.Text.Json;
using Patitas_felices.Models;

namespace Patitas_felices.Services
{
    public interface IApiService
    {
        Task<List<Cita>> GetCitasAsync(int usuarioId);
        Task<Cita> GetCitaByIdAsync(int id);
        Task<Cita> CreateCitaAsync(Cita cita);
        Task<bool> DeleteCitaAsync(int id);
        Task<Usuario> LoginAsync(string nombreUsuario, string password);
        Task<Usuario> RegisterAsync(Usuario usuario);
        Task<bool> CheckUserExistsAsync(string nombreUsuario);
    }

    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ApiService(string baseUrl)
        {
            _baseUrl = baseUrl;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<List<Cita>> GetCitasAsync(int usuarioId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/api/Citas/usuario/{usuarioId}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error API: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                    return new List<Cita>();
                }

                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Cita>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<Cita>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener citas: {ex.Message}");
                return new List<Cita>();
            }
        }

        public async Task<Cita> GetCitaByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/api/Citas/{id}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Cita>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener cita: {ex.Message}");
                return null;
            }
        }

        public async Task<Cita> CreateCitaAsync(Cita cita)
        {
            try
            {
                var json = JsonSerializer.Serialize(cita);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/api/Citas", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error API al crear cita: {response.StatusCode} - {errorContent}");
                    throw new Exception($"Error del servidor: {response.StatusCode}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Cita>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear cita: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteCitaAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/api/Citas/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar cita: {ex.Message}");
                return false;
            }
        }

        public async Task<Usuario> LoginAsync(string nombreUsuario, string password)
        {
            try
            {
                var loginData = new { nombreUsuario, password };
                var json = JsonSerializer.Serialize(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/api/Usuarios/login", content);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error API login: {response.StatusCode}");
                    return null;
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Usuario>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en login: {ex.Message}");
                return null;
            }
        }

        public async Task<Usuario> RegisterAsync(Usuario usuario)
        {
            try
            {
                var json = JsonSerializer.Serialize(usuario);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/api/Usuarios/register", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error API registro: {response.StatusCode} - {errorContent}");
                    throw new Exception($"Error del servidor: {response.StatusCode}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Usuario>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en registro: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CheckUserExistsAsync(string nombreUsuario)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/api/Usuarios/exists/{nombreUsuario}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<bool>(content);
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar usuario: {ex.Message}");
                return false;
            }
        }
    }
}