using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Domain.Entities
{
    public class Puan
    {
        public int Id { get; set; }

        [Required]
        public int UstaId { get; set; }

        [Required]
        public int KullaniciId { get; set; }

        [Range(1, 5)]
        public int Temizlik { get; set; }

        [Range(1, 5)]
        public int Davranis { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        [Range(1, 5)]
        public int Fiyat { get; set; }

        public string? Yorum { get; set; }

        // Navigation properties
        public virtual Kullanici Kullanici { get; set; }
        public virtual Usta Usta { get; set; }
    }

}
