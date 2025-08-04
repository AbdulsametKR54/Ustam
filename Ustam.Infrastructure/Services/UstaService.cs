using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ustam.Application.Interfaces;
using Ustam.Infrastructure.Data;
using Ustam.Application.DTOs;
using Ustam.Domain.Entities;

namespace Ustam.Infrastructure.Services
{
    public class UstaService:IUstaService
    {
        private readonly UstamDbContext _context;
        public UstaService(UstamDbContext context)
        {
            _context = context;
        }

        public async Task<List<Usta>> GetAllAsync()
        {
            return await _context.Ustalar.ToListAsync();
        }

        public async Task<Usta?> GetByIdAsync(int id)
        {
            return await _context.Ustalar.FindAsync(id);
        }

        public async Task AddAsync(Usta usta)
        {
            await _context.Ustalar.AddAsync(usta);
            await _context.SaveChangesAsync();
        }
        
        public async Task DeleteAsync(int id)
        {
            var usta = await _context.Ustalar.FindAsync(id);
            if (usta != null)
            {
                _context.Ustalar.Remove(usta);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Usta>> AraAsync(string? sehir, string? meslek, string? adSoyad)
        {
            var query = _context.Ustalar.AsQueryable();

            if (!string.IsNullOrEmpty(sehir))
                query = query.Where(x => x.Sehir.Contains(sehir));

            if (!string.IsNullOrEmpty(meslek))
                query = query.Where(x => x.Meslek.Contains(meslek));

            if (!string.IsNullOrEmpty(adSoyad))
                query = query.Where(x => x.AdSoyad.Contains(adSoyad));

            var ustalar = await query.ToListAsync();

            return ustalar.Select(x => new Usta
            {
                Id = x.Id,
                AdSoyad = x.AdSoyad,
                Meslek = x.Meslek,
                Sehir = x.Sehir,
                Ilce = x.Ilce
            }).ToList();
        }

        public async Task<UstaDto?> GetByKullaniciIdAsync(int kullaniciId)
        {
            var usta = await _context.Ustalar
                .Include(u => u.Kullanici)
                .FirstOrDefaultAsync(u => u.KullaniciId == kullaniciId);

            if (usta == null)
                return null;

            return new UstaDto
            {
                Id = usta.Id,
                AdSoyad = usta.AdSoyad,
                Email = usta.Kullanici.Email,
                Telefon = usta.Telefon,
                Sehir = usta.Sehir,
                Ilce = usta.Ilce,
                Meslek = usta.Meslek
            };
        }

        public async Task UpdateAsync(UstaDto ustaDto)
        {
            var usta = await _context.Ustalar.FindAsync(ustaDto.Id);
            if (usta == null)
                return; // veya uygun exception fırlatabilirsin

            // DTO'daki alanları entity'ye set et
            usta.AdSoyad = ustaDto.AdSoyad;
            usta.Meslek = ustaDto.Meslek;
            usta.Sehir = ustaDto.Sehir;
            usta.Ilce = ustaDto.Ilce;
            usta.Telefon = ustaDto.Telefon;
            usta.KonumEnlem = ustaDto.KonumEnlem;
            usta.KonumBoylam = ustaDto.KonumBoylam;

            _context.Ustalar.Update(usta);
            await _context.SaveChangesAsync();
        }

    }
}
