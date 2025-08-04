using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ustam.Application.Interfaces;
using Ustam.Infrastructure.Data;
using Ustam.Domain.Entities;
using Ustam.Application.DTOs;

namespace Ustam.Infrastructure.Services
{
    public class TalepService : ITalepService
    {
        private readonly UstamDbContext _context;
        public TalepService(UstamDbContext context)
        {
            _context = context;
        }

        public async Task<List<TalepDto>> GetAllAsync()
        {
            return await _context.Talepler
                .Select(t => new TalepDto
                {
                    Id = t.Id,
                    KullaniciId = t.KullaniciId,
                    UstaId = t.UstaId,
                    Aciklama = t.Aciklama,
                    Tarih = t.Tarih,
                    Durum = t.Durum
                })
                .ToListAsync();
        }

        public async Task<TalepDto?> GetByIdAsync(int id)
        {
            var t = await _context.Talepler.FindAsync(id);
            if (t == null) return null;

            return new TalepDto
            {
                Id = t.Id,
                KullaniciId = t.KullaniciId,
                UstaId = t.UstaId,
                Aciklama = t.Aciklama,
                Tarih = t.Tarih,
                Durum = t.Durum
            };
        }

        public async Task AddAsync(TalepDto dto)
        {
            var entity = new Talep
            {
                KullaniciId = dto.KullaniciId,
                UstaId = dto.UstaId,
                Aciklama = dto.Aciklama,
                Tarih = dto.Tarih,
                Durum = dto.Durum
            };

            await _context.Talepler.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TalepDto dto)
        {
            var entity = await _context.Talepler.FindAsync(dto.Id);
            if (entity == null) return;

            entity.KullaniciId = dto.KullaniciId;
            entity.UstaId = dto.UstaId;
            entity.Aciklama = dto.Aciklama;
            entity.Tarih = dto.Tarih;
            entity.Durum = dto.Durum;

            _context.Talepler.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var talep = await _context.Talepler.FindAsync(id);
            if (talep != null)
            {
                _context.Talepler.Remove(talep);
                await _context.SaveChangesAsync();
            }
        }
    }
}
