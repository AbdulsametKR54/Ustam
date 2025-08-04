using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ustam.Domain.Entities;

namespace Ustam.Application.Interfaces
{
    public interface IUstaBasvuruService
    {
        Task<List<UstaBasvuru>> GetAllAsync();
        Task<UstaBasvuru> GetByIdAsync(int id);
        Task<UstaBasvuru> CreateAsync(UstaBasvuru ustaBasvuru);
        Task UpdateDurumAsync(int id, string yeniDurum);
        Task DeleteAsync(int id);
    }
}
