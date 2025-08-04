using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Domain.Entities
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string SifreHash { get; set; } //Şifre Hash'li tutulacak
        public string Rol { get; set; } //"Musteri", "Usta", "Admin"
        public string? Telefon { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Talep>? Talepler { get; set; }
        public ICollection<Puan>? Puanlar { get; set; }
        public ICollection<Bildirim>? Bildirimler { get; set; }

    }
}
