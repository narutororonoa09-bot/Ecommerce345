using System.ComponentModel.DataAnnotations;

namespace WebUI.Models
{
    public class ProfileViewModel
    {
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazınız.")]
        [Display(Name = "E-Posta Adresi")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Telefon Numarası")]
        public string? PhoneNumber { get; set; }

        // 🎯 SATICI / MAĞAZA ÖZEL BİLGİLERİ
        public bool IsSeller { get; set; }

        [Display(Name = "Mağaza Adı / Unvanı")]
        public string? StoreName { get; set; }

        [Display(Name = "Vergi Numarası")]
        public string? TaxNumber { get; set; }

        [Display(Name = "Vergi Dairesi")]
        public string? TaxOffice { get; set; }

        [Display(Name = "Mağaza İletişim Telefonu")]
        public string? ContactPhone { get; set; }

        [Display(Name = "Mağaza İletişim E-Postası")]
        public string? ContactEmail { get; set; }

        // ŞİFRE DEĞİŞTİRME
        [DataType(DataType.Password)]
        [Display(Name = "Mevcut Şifre")]
        public string? CurrentPassword { get; set; }

        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Yeni şifre en az 6 karakter olmalıdır.")]
        [Display(Name = "Yeni Şifre")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor.")]
        [Display(Name = "Yeni Şifre Tekrarı")]
        public string? ConfirmNewPassword { get; set; }
    }
}