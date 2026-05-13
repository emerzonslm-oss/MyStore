using System.ComponentModel.DataAnnotations;

namespace MyStore.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? ImageName { get; set; } = null;

        public Category? Category { get; set; }

    }
}
