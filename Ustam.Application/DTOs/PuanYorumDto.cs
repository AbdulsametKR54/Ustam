using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Application.DTOs
{
    public class PuanYorumDto
    {
        public int Id { get; set; }
        public int Temizlik { get; set; }
        public int Davranis { get; set; }
        public int Fiyat { get; set; }
        public string? Yorum { get; set; }
        public DateTime Tarih { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;
    }
}
