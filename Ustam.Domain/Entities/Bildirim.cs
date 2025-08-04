using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Domain.Entities
{
    public class Bildirim
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public string Mesaj { get; set; }
        public bool Okundu { get; set; } = false;
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Property
        public Kullanici Kullanici { get; set; }
    }

}
