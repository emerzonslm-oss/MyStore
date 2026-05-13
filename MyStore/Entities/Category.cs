using System.ComponentModel.DataAnnotations;

namespace MyStore.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        [Required]
        public string Nombre { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
