using System.ComponentModel.DataAnnotations;

namespace UIStoreAppMvc.Models
{
    public class CorporatePaymentViewModel
    {
        [Required(ErrorMessage = "Kart sahibinin adý zorunludur")]
        [Display(Name = "Kart Sahibinin Adý")]
        public string CardHolderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kart numarasý zorunludur")]
        [Display(Name = "Kart Numarasý")]
        [StringLength(19, MinimumLength = 16, ErrorMessage = "Geçerli bir kart numarasý giriniz")]
        [RegularExpression(@"^[\d\s]+$", ErrorMessage = "Sadece rakam giriniz")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Son kullanma tarihi zorunludur")]
        [Display(Name = "Son Kullanma Tarihi (AA/YY)")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/([0-9]{2})$", ErrorMessage = "Geçerli bir tarih giriniz (AA/YY)")]
        public string ExpiryDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "CVV zorunludur")]
        [Display(Name = "CVV")]
        [StringLength(4, MinimumLength = 3, ErrorMessage = "CVV 3 veya 4 haneli olmalýdýr")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Sadece rakam giriniz")]
        public string Cvv { get; set; } = string.Empty;

        public decimal Amount { get; set; } = 100.00m;
    }
}
