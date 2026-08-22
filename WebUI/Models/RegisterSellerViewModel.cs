using System.ComponentModel.DataAnnotations;

namespace WebUI.Models
{
    public class RegisterSellerViewModel
    {
        // --- KULLANICI BİLGİLERİ ---
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-Posta Adresi")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Girdiğiniz şifreler eşleşmiyor.")]
        [Display(Name = "Şifre Tekrarı")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // --- KURUMSAL MAĞAZA BİLGİLERİ ---
        [Required(ErrorMessage = "Mağaza adı zorunludur.")]
        [Display(Name = "Mağaza / Şirket Unvanı")]
        public string StoreName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vergi numarası zorunludur.")]
        [Display(Name = "Vergi Numarası / T.C. Kimlik No")]
        public string TaxNumber { get; set; } = string.Empty;

        [Display(Name = "Vergi Dairesi")]
        public string? TaxOffice { get; set; }

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        [Display(Name = "Mağaza Telefon Numarası")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mağaza adresi zorunludur.")]
        [Display(Name = "Mağaza / Şirket Adresi")]
        public string StoreAddress { get; set; } = string.Empty;
    }
}