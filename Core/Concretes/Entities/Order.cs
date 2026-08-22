using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class Order : BaseEntity
    {
        public string AppUserId { get; set; } = null!;
        public virtual AppUser AppUser { get; set; } = null!;

        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }

        // Sipariş Durumu: "Hazırlanıyor", "Kargoda", "Teslim Edildi", "İptal Edildi"
        public string OrderStatus { get; set; } = "Hazırlanıyor";

        // Teslimat Bilgileri
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}