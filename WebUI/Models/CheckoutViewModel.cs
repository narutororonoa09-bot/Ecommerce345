using System.ComponentModel.DataAnnotations;

namespace WebUI.Models
{
    public class CheckoutViewModel
    {
        // --- TESLİMAT BİLGİLERİ ---
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon giriniz.")]
        [Display(Name = "Telefon Numarası")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir bilgisi zorunludur.")]
        [Display(Name = "Şehir")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açık adres zorunludur.")]
        [Display(Name = "Teslimat Adresi")]
        public string Address { get; set; } = string.Empty;

        // --- ÖDEME BİLGİLERİ (Simüle Edilecek) ---
        [Required(ErrorMessage = "Kart üzerindeki isim zorunludur.")]
        [Display(Name = "Kart Üzerindeki İsim")]
        public string CardName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kart numarası zorunludur.")]
        [Display(Name = "Kart Numarası")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Son kullanma tarihi zorunludur.")]
        [Display(Name = "Son Kullanma Tarihi (A.A/Y.Y)")]
        public string ExpirationDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "CVC kodu zorunludur.")]
        [Display(Name = "CVC / CVV")]
        public string Cvc { get; set; } = string.Empty;
    }
}