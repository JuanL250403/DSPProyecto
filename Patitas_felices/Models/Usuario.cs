using System.ComponentModel.DataAnnotations;

namespace Patitas_felices.Models
{
    public class Usuario
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [StringLength(50, ErrorMessage = "El usuario no puede tener más de 50 caracteres")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(255, ErrorMessage = "La contraseña no puede tener más de 255 caracteres")]
        public string Password { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string NombreCompleto { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public virtual ICollection<Cita> Citas { get; set; }

    }
}
