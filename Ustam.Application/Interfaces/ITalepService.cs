using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ustam.Application.DTOs;
using Ustam.Domain.Entities;

namespace Ustam.Application.Interfaces
{
    public interface ITalepService
    {
        Task<List<TalepDto>> GetAllAsync();
        Task<TalepDto?> GetByIdAsync(int id);
        Task AddAsync(TalepDto talepDto);
        Task UpdateAsync(TalepDto talepDto);
        Task DeleteAsync(int id);

    }
}
