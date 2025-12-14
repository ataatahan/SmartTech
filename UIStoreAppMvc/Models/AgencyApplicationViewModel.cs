using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace UIStoreAppMvc.Models
{
    public class AgencyApplicationViewModel
    {
        [Required(ErrorMessage = "Ajans/Þirket adý zorunludur")] 
        [Display(Name = "Ajans/Þirket Adý")] 
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vergi numarasý zorunludur")] 
        [Display(Name = "Vergi Numarasý")] 
        public string TaxNumber { get; set; } = string.Empty;

        [Display(Name = "Web Sitesi")] 
        [Url(ErrorMessage = "Geçerli bir URL giriniz")] 
        public string? Website { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur")] 
        [EmailAddress] 
        [Display(Name = "Ýletiþim E-postasý")] 
        public string ContactEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur")] 
        [Display(Name = "Ýletiþim Telefonu")] 
        public string ContactPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yetki/Referans belgesi yükleyiniz")] 
        [Display(Name = "Belge (PDF/JPG/PNG)")] 
        public IFormFile Document { get; set; } = default!;
    }
}
