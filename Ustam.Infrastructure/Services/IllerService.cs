using Microsoft.EntityFrameworkCore;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;
using Ustam.Infrastructure.Data;

namespace Ustam.Infrastructure.Services
{
    public class IllerService : IIlService
    {
        private readonly UstamDbContext _context;

        public IllerService(UstamDbContext context)
        {
            _context = context;
        }

        public async Task<List<Il>> GetAllIllerAsync()
        {
            return await _context.Iller.ToListAsync();
        }

        public async Task<Il?> GetIlByIdAsync(int id)
        {
            return await _context.Iller.FirstOrDefaultAsync(i => i.Id == id);
        }
    }
}
