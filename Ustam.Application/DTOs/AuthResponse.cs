using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Application.DTOs
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public int KullaniciId { get; set; }
        public string Rol { get; set; }
    }
}
