using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Ustam.Domain.Entities
{
    public class UstaBasvuru
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public string Meslek { get; set; }
        public string Sehir { get; set; }
        public string Ilce { get; set; }
        public string Telefon { get; set; }
        public string Aciklama { get; set; }
        public string Durum { get; set; } = "Bekliyor";
        public DateTime BasvuruTarihi { get; set; } = DateTime.Now;

        public Kullanici Kullanici { get; set; }
    }
}

