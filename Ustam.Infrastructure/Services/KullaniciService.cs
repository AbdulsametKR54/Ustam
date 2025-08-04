using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ustam.Application.Interfaces;
using Ustam.Infrastructure.Data;
using Ustam.Domain.Entities;

namespace Ustam.Infrastructure.Services
{
    public class KullaniciService:IKullaniciService
    {
        private readonly UstamDbContext _context;
        public KullaniciService(UstamDbContext context)
        {
            _context = context;
        }

        public async Task<List<Kullanici>> GetAllAsync(bool? isActive = null)
        {
            var query = _context.Kullanicilar.AsQueryable();

            if (isActive.HasValue)
            {
                query = query.Where(k => k.IsActive == isActive.Value);
            }

            return await query.ToListAsync();
        }


        public async Task<Kullanici?> GetByIdAsync(int id)
        {
            return await _context.Kullanicilar.FindAsync(id);
        }

        public async Task AddAsync(Kullanici kullanici)
        {
            await _context.Kullanicilar.AddAsync(kullanici);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Kullanici kullanici)
        {
            _context.Kullanicilar.Update(kullanici);
            await _context.SaveChangesAsync();
        }
        
        public async Task DeleteAsync(int id)
        {
            var kullanici = await _context.Kullanicilar.FindAsync(id);
            if (kullanici != null)
            {
                _context.Kullanicilar.Remove(kullanici);
                await _context.SaveChangesAsync();
            }
        }
    }
}
