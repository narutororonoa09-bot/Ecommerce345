namespace Ecommerce345.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }

        // Toplam Fiyat (Fiyat x Adet)
        public decimal Total => Price * Quantity;
    }
}