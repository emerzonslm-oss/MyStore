namespace MyStore.Models
{
    public class CartItemVM
    {
        public int ProductId { get; set; }
        public string ImageName { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
    }
}
