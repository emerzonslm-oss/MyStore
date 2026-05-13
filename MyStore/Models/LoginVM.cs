using System.ComponentModel.DataAnnotations;

namespace MyStore.Models
{
    public class LoginVM
    {
        [Required]
        public string Correo { get; set; }
        [Required]
        public string Contraseña { get; set; }
    }
}
