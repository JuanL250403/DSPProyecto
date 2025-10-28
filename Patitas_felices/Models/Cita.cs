using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Patitas_felices.Models
{
    public class Cita
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El usuario es requerido")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El tipo de cita es requerido")]
        [StringLength(20)]
        public string TipoCita { get; set; }

        [Required(ErrorMessage = "La fecha es requerida")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La hora es requerida")]
        [DataType(DataType.Time)]
        public TimeSpan Hora { get; set; }

        [Required(ErrorMessage = "El nombre del dueño es requerido")]
        [StringLength(100)]
        public string NombreCompletoDueno { get; set; }

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        [StringLength(100)]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El teléfono es requerido")]
        [StringLength(15)]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El tipo de animal es requerido")]
        [StringLength(50)]
        public string TipoAnimal { get; set; }

        [Required(ErrorMessage = "El nombre de la mascota es requerido")]
        [StringLength(50)]
        public string NombreMascota { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;


    }
}