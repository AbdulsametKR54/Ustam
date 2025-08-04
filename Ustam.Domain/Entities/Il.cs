using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Domain.Entities
{
    public class Il
    {
        public int Id { get; set; }
        public string Ad { get; set; }

        public ICollection<Ilce>? Ilceler { get; set; }
    }

}
