using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Application.DTOs
{
    public class DashboardStatsDto
    {
        public int ToplamKullanici { get; set; }
        public int AktifKullanici { get; set; }
        public int PasifKullanici { get; set; }
        public int ToplamUsta { get; set; }
        public int BekleyenUstaBasvuru { get; set; }
        public int ToplamTalep { get; set; }
        public double OrtalamaPuan { get; set; }
    }

}
