using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Application.DTOs
{
    public class TalepDto
    {
        public int Id {  get; set; }
        public int KullaniciId {  get; set; }
        public int UstaId {  get; set; }
        public string? MusteriAdSoyad {  get; set; }
        public string? Aciklama { get; set; } = string.Empty;
        public DateTime Tarih {  get; set; }
        public string Durum { get; set; } = "Beklemede";
    }
}
