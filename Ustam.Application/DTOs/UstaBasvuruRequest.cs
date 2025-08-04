using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Application.DTOs
{
    public class UstaBasvuruRequest
    {
        [Required(ErrorMessage = "Kullanıcı ID zorunludur")]
        public int KullaniciId { get; set; }

        [Required(ErrorMessage = "Meslek alanı zorunludur")]
        public string Meslek { get; set; }

        [Required(ErrorMessage = "Şehir seçimi zorunludur")]
        public string Sehir { get; set; }

        [Required(ErrorMessage = "İlçe seçimi zorunludur")]
        public string Ilce { get; set; }

        [Required(ErrorMessage = "Telefon zorunludur")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "Telefon numarası 11 haneli olmalı")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Telefon sadece rakam içermelidir")]
        public string Telefon { get; set; }

        public string Aciklama { get; set; }
    }

}
