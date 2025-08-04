using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Domain.Entities
{
    public class Ilce
    {
        public int Id { get; set; }
        public string Ad { get; set; }

        public int IlId { get; set; }
        public Il Il { get; set; }
    }
}
