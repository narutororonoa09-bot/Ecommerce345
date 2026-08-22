using Core.Concretes.Entities;
using Ecommerce345.Models;

namespace WebUI.Models
{
    public class Cart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public void AddItem(Product product, int quantity = 1)
        {
            var item = Items.FirstOrDefault(p => p.ProductId == product.Id);

            // Ürünün ilk resmini alıyoruz, resim yoksa varsayılan görsel koyuyoruz
            var firstImage = product.Images?.FirstOrDefault()?.ImageUrl ?? "https://via.placeholder.com/150?text=Resim+Yok";

            if (item == null)
            {
                Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity,
                    ImageUrl = firstImage
                });
            }
            else
            {
                item.Quantity += quantity;
            }
        }

        public void RemoveItem(int productId)
        {
            Items.RemoveAll(i => i.ProductId == productId);
        }

        public decimal ComputeTotalValue() => Items.Sum(e => e.Price * e.Quantity);

        public void Clear() => Items.Clear();
    }
}