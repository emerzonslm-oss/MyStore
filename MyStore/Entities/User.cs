using System.ComponentModel.DataAnnotations;

namespace MyStore.Entities
{
    public class User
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

        public ICollection<Order> Orders { get; set; }

    }
}
