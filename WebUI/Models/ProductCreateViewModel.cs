using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace WebUI.Models
{
    public class ProductCreateViewModel
    {
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [Display(Name = "Ürün Adı")]
        public string Name { get; set; } = null!;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Display(Name = "Fiyat (TL)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stok zorunludur.")]
        [Display(Name = "Stok Adedi")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "SKU (Ürün Kodu) zorunludur.")]
        [Display(Name = "Ürün Kodu (SKU)")]
        public string SKU { get; set; } = null!;

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Display(Name = "Marka")]
        public int BrandId { get; set; }

        [Display(Name = "Mağaza")]
        public int StoreId { get; set; }

        // 🎯 ÇOKLU DOSYA SEÇİMİ İÇİN LIST
        [Display(Name = "Ürün Görselleri (Birden Fazla Seçebilirsiniz)")]
        public List<IFormFile>? ImageFiles { get; set; }
    }
}