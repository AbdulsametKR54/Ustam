using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;
using Ustam.Infrastructure.Data;

namespace Ustam.Infrastructure.Services
{
    public class UstaBasvuruService:IUstaBasvuruService
    {
        private readonly UstamDbContext _context;
        public UstaBasvuruService(UstamDbContext context)
        {
            _context = context;
        }

        public async Task<List<UstaBasvuru>> GetAllAsync()
        {
            return await _context.UstaBasvurular.Include(x=>x.Kullanici).ToListAsync();
        }
        public async Task<UstaBasvuru> GetByIdAsync(int id)
        {
            return await _context.UstaBasvurular.Include(x => x.Kullanici).FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<UstaBasvuru> CreateAsync(UstaBasvuru ustaBasvuru)
        {
            _context.UstaBasvurular.Add(ustaBasvuru);
            await _context.SaveChangesAsync();
            return ustaBasvuru;
        }
        public async Task UpdateDurumAsync(int id,string yeniDurum)
        {
            var basvuru = await _context.UstaBasvurular.FindAsync(id);
            if (basvuru != null)
            {
                basvuru.Durum = yeniDurum;
                await _context.SaveChangesAsync();
            }
        }
        public async Task DeleteAsync(int id)
        {
            var basvuru = await _context.UstaBasvurular.FindAsync(id);
            if (basvuru != null)
            {
                _context.UstaBasvurular.Remove(basvuru);
                await _context.SaveChangesAsync();
            }
        }

    }
}
