using System.ComponentModel.DataAnnotations;

namespace MyStore.Models
{
    public class UserVM
    {
        public int UserId { get; set; }
        [Required]
        public string Nombre_Completo { get; set; }
        [Required]
        public string Correo { get; set; }
        [Required]
        public string Contraseña { get; set; }
        [Required]
        public string Type { get; set; }

        [Required]
        public string RepetirContraseña { get; set; }
    }
}
