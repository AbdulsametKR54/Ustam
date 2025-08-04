using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ustam.Domain.Entities;

namespace Ustam.Application.Interfaces
{
    public interface IKullaniciService
    {
        Task<List<Kullanici>> GetAllAsync(bool? isActive = null);
        Task<Kullanici?> GetByIdAsync(int id);
        Task AddAsync(Kullanici kullanici);
        Task UpdateAsync(Kullanici kullanici);
        Task DeleteAsync(int id);

    }
}
