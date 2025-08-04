using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ustam.Domain.Entities;
using Ustam.Application.DTOs;

namespace Ustam.Application.Interfaces
{
    public interface IUstaService
    {
        Task<List<Usta>> GetAllAsync();
        Task<Usta?> GetByIdAsync(int id);
        Task AddAsync(Usta usta);
        Task UpdateAsync(UstaDto ustaDto);
        Task DeleteAsync(int id);
        Task<List<Usta>> AraAsync(string? sehir, string? meslek, string? adSoyad);
        Task<UstaDto> GetByKullaniciIdAsync(int kullaniciId);

    }
}
