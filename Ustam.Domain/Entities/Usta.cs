using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Domain.Entities
{
    public class Usta
    {
        public int Id { get; set; }

        public int KullaniciId { get; set; } // Bağlantı kurulacak yer
        public string AdSoyad { get; set; }
        public string Meslek { get; set; }
        public string Sehir { get; set; }
        public string Ilce { get; set; }
        public double KonumEnlem { get; set; }
        public double KonumBoylam { get; set; }
        public string Telefon { get; set; }
        public float OrtalamaPuan { get; set; }

        public Kullanici Kullanici { get; set; }
        public ICollection<Talep>? Talepler { get; set; }
        public ICollection<Puan>? Puanlar { get; set; }
    }
}
