using Microsoft.EntityFrameworkCore;
using Ustam.Application.DTOs;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;
using Ustam.Infrastructure.Data;

namespace Ustam.Infrastructure.Services
{
    public class PuanService : IPuanService
    {
        private readonly UstamDbContext _context;

        public PuanService(UstamDbContext context)
        {
            _context = context;
        }

        public async Task<List<Puan>> GetAllAsync()
        {
            return await _context.Puanlar.ToListAsync();
        }

        public async Task<Puan?> GetByIdAsync(int id)
        {
            return await _context.Puanlar.FindAsync(id);
        }

        public async Task<Puan?> GetByUstaAndKullaniciAsync(int ustaId, int kullaniciId)
        {
            return await _context.Puanlar.FirstOrDefaultAsync(
                p => p.UstaId == ustaId && p.KullaniciId == kullaniciId
            );
        }

        public async Task AddAsync(Puan puan)
        {
            if (puan.Tarih == default)
                puan.Tarih = DateTime.Now;

            await _context.Puanlar.AddAsync(puan);
            await _context.SaveChangesAsync();
            await OrtalamaPuanHesaplaVeKaydet(puan.UstaId);
        }

        public async Task UpdateAsync(Puan puan)
        {
            _context.Puanlar.Update(puan);
            await _context.SaveChangesAsync();
            await OrtalamaPuanHesaplaVeKaydet(puan.UstaId);
        }

        public async Task DeleteAsync(int id)
        {
            var puan = await _context.Puanlar.FindAsync(id);
            if (puan != null)
            {
                int ustaId = puan.UstaId;
                _context.Puanlar.Remove(puan);
                await _context.SaveChangesAsync();
                await OrtalamaPuanHesaplaVeKaydet(ustaId);
            }
        }

        private async Task OrtalamaPuanHesaplaVeKaydet(int ustaId)
        {
            var puanlar = await _context.Puanlar
                .Where(p => p.UstaId == ustaId)
                .ToListAsync();

            if (puanlar.Count == 0)
                return;

            float ortalama = (float)puanlar
                .Select(p => (p.Temizlik + p.Davranis + p.Fiyat) / 3.0)
                .Average();

            var usta = await _context.Ustalar.FindAsync(ustaId);
            if (usta != null)
            {
                usta.OrtalamaPuan = ortalama;
                _context.Ustalar.Update(usta);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<PuanYorumDto>> GetYorumlarByUstaIdAsync(int ustaId)
        {
            var yorumlar = await _context.Puanlar
                .Where(p => p.UstaId == ustaId && !string.IsNullOrEmpty(p.Yorum))
                .Include(p => p.Kullanici) // Kullanıcı bilgisi için Include gerekiyor
                .OrderByDescending(p => p.Tarih)
                .Select(p => new PuanYorumDto
                {
                    Id = p.Id,
                    Temizlik = p.Temizlik,
                    Davranis = p.Davranis,
                    Fiyat = p.Fiyat,
                    Yorum = p.Yorum,
                    Tarih = p.Tarih != default ? p.Tarih : DateTime.MinValue,
                    KullaniciAdi = p.Kullanici.AdSoyad
                })
                .ToListAsync();

            return yorumlar;
        }
    }
}
