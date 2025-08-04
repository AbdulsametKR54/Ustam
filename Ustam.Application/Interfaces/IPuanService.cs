using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ustam.Application.DTOs;
using Ustam.Domain.Entities;

namespace Ustam.Application.Interfaces
{
    public interface IPuanService
    {
        Task<List<Puan>> GetAllAsync();
        Task<Puan?> GetByIdAsync(int id);
        Task AddAsync(Puan puan);
        Task UpdateAsync(Puan puan);
        Task DeleteAsync(int id);
        Task<Puan?> GetByUstaAndKullaniciAsync(int ustaId, int kullaniciId);
        Task<List<PuanYorumDto>> GetYorumlarByUstaIdAsync(int ustaId);
    }
}
