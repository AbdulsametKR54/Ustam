using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;
using Ustam.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ustam.Infrastructure.Services
{
    public class IlceService : IIlceService
    {
        private readonly UstamDbContext _context;

        public IlceService(UstamDbContext context)
        {
            _context = context;
        }

        public async Task<List<Ilce>> GetAllIlcelerAsync()
        {
            return await _context.Ilceler.ToListAsync();
        }

        public async Task<Ilce?> GetIlceByIdAsync(int id)
        {
            return await _context.Ilceler.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<List<Ilce>> GetIlcelerByIlIdAsync(int ilId)
        {
            return await _context.Ilceler
                .Where(i => i.IlId == ilId)
                .ToListAsync();
        }
    }
}
