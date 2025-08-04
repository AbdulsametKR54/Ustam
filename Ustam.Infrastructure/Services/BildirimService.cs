using Microsoft.EntityFrameworkCore;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;
using Ustam.Infrastructure.Data;
using Ustam.Application.Dtos;

namespace Ustam.Infrastructure.Services
{
    public class BildirimService : IBildirimService
    {
        private readonly UstamDbContext _context;

        public BildirimService(UstamDbContext context)
        {
            _context = context;
        }

        public async Task<List<BildirimDto>> GetBildirimlerAsync(int kullaniciId)
        {
            return await _context.Bildirim
                .Where(b => b.KullaniciId == kullaniciId)
                .OrderByDescending(b => b.OlusturmaTarihi)
                .Select(b => new BildirimDto
                {
                    Id = b.Id,
                    Icerik = b.Mesaj,
                    OkunduMu = b.Okundu,
                    Tarih = b.OlusturmaTarihi
                })
                .ToListAsync();
        }

        public async Task BildirimOkunduYapAsync(int bildirimId)
        {
            var bildirim = await _context.Bildirim.FindAsync(bildirimId);
            if (bildirim != null)
            {
                bildirim.Okundu = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task BildirimEkleAsync(int kullaniciId, string mesaj)
        {
            var bildirim = new Bildirim
            {
                KullaniciId = kullaniciId,
                Mesaj = mesaj,
                OlusturmaTarihi = DateTime.Now
            };

            _context.Bildirim.Add(bildirim);
            await _context.SaveChangesAsync();
        }
    }

}
