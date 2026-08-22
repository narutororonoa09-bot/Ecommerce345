using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace WebUI.Models
{
    public class ProductImageDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class ProductEditViewModel
    {
        public int Id { get; set; }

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

        // 🎯 FOTOĞRAF SİLME İÇİN ID VE URL LİSTESİ
        [Display(Name = "Mevcut Görseller")]
        public List<ProductImageDto> ExistingImages { get; set; } = new List<ProductImageDto>();

        // ÇOKLU DOSYA YÜKLEME
        [Display(Name = "Yeni Görseller Ekle (Birden Fazla Seçebilirsiniz)")]
        public List<IFormFile>? ImageFiles { get; set; }

        // TEKNİK ÖZELLİKLER
        public string? Ram { get; set; }
        public string? Storage { get; set; }
        public string? Cpu { get; set; }
        public string? Screen { get; set; }
        public string? Battery { get; set; }
        public string? BatteryLife { get; set; }
        public string? Dimensions { get; set; }
        public string? Warranty { get; set; }
    }
}