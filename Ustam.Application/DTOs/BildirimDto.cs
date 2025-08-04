using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Application.Dtos
{
    public class BildirimDto
    {
        public int Id { get; set; }
        public string Icerik { get; set; }
        public bool OkunduMu { get; set; }
        public DateTime Tarih { get; set; }
    }
}

