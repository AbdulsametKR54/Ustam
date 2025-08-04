using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Domain.Entities
{
    public class Talep
    {
        public int Id { get; set; }

        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; }

        public int UstaId { get; set; }
        public Usta Usta { get; set; }

        public string Aciklama { get; set; }
        public DateTime Tarih { get; set; }
        public string Durum { get; set; } //"Beklemede", "Onaylandı","Tamamlandı"
    }
}
