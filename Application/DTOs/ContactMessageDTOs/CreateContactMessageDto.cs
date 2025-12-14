using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ContactMessageDTOs
{
    public record CreateContactMessageDto
    {
        [Required(ErrorMessage = "Ad Soyad alanı boş geçilemez!")]
        [StringLength(200, ErrorMessage = "Ad Soyad en fazla 200 karakter olabilir!")]
        public string Name { get; init; }

        [Required(ErrorMessage = "E-posta alanı boş geçilemez!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        [StringLength(200, ErrorMessage = "E-posta en fazla 200 karakter olabilir!")]
        public string Email { get; init; }

        [Required(ErrorMessage = "Konu alanı boş geçilemez!")]
        [StringLength(300, ErrorMessage = "Konu en fazla 300 karakter olabilir!")]
        public string Subject { get; init; }

        [Required(ErrorMessage = "Mesaj alanı boş geçilemez!")]
        [StringLength(2000, ErrorMessage = "Mesaj en fazla 2000 karakter olabilir!")]
        public string Message { get; init; }
    }
}
