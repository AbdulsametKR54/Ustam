using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ustam.Application.Interfaces
{
    public interface IAdminService
    {
        Task<int> GetToplamKullaniciSayisiAsync();
        Task<int> GetAktifKullaniciSayisiAsync();
        Task<int> GetPasifKullaniciSayisiAsync();
        Task<int> GetUstaSayisiAsync();
        Task<int> GetBekleyenUstaBasvuruAsync();
        Task<int> GetToplamTalepSayisiAsync();
        Task<double> GetOrtalamaPuanAsync();
    }
}
