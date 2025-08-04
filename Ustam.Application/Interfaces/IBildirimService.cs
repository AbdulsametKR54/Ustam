using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ustam.Domain.Entities;
using Ustam.Application.Dtos;

namespace Ustam.Application.Interfaces
{
    public interface IBildirimService
    {
        Task<List<BildirimDto>> GetBildirimlerAsync(int kullaniciId);
        Task BildirimOkunduYapAsync(int bildirimId);
        Task BildirimEkleAsync(int kullaniciId, string mesaj);
    }
}
