using System.ComponentModel.DataAnnotations;

namespace MyStore.Models
{
    public class CategoryVM
    {
        public int CategoryId { get; set; }
        [Required]
        public string Nombre { get; set; }
    }
}
