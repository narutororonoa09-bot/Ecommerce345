using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class ProductReview : BaseEntity
    {
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public string AppUserId { get; set; } = null!;
        public string UserName { get; set; } = string.Empty;

        public int Rating { get; set; } // 1 - 5 Yıldız
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}