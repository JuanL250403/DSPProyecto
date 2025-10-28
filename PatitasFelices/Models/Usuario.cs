using System.ComponentModel.DataAnnotations;

namespace PatitasFelices.API.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        public string NombreUsuario { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string NombreCompleto { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}