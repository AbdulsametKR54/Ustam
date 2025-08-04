using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ustam.Application.DTOs;
using Ustam.Application.Interfaces;
using Ustam.Infrastructure.Data;

namespace Ustam.Infrastructure.Services
{
    public class AdminService : IAdminService
    {
        private readonly UstamDbContext _context;

        public AdminService(UstamDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetToplamKullaniciSayisiAsync()
        {
            return await _context.Kullanicilar.CountAsync();
        }

        public async Task<int> GetAktifKullaniciSayisiAsync()
        {
            return await _context.Kullanicilar.CountAsync(k => k.IsActive);
        }

        public async Task<int> GetPasifKullaniciSayisiAsync()
        {
            var toplam = await GetToplamKullaniciSayisiAsync();
            var aktif = await GetAktifKullaniciSayisiAsync();
            return toplam - aktif;
        }

        public async Task<int> GetUstaSayisiAsync()
        {
            return await _context.Ustalar.CountAsync();
        }

        public async Task<int> GetBekleyenUstaBasvuruAsync()
        {
            return await _context.UstaBasvurular.CountAsync(u => u.Durum == "Bekliyor");
        }

        public async Task<int> GetToplamTalepSayisiAsync()
        {
            return await _context.Talepler.CountAsync();
        }

        public async Task<double> GetOrtalamaPuanAsync()
        {
            return await _context.Puanlar.AnyAsync()
                 ? Math.Round(await _context.Puanlar.AverageAsync(y => (y.Temizlik + y.Davranis + y.Fiyat) / 3.0), 2)
                 : 0;

        }
    }
}
