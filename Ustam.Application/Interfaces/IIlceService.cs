using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ustam.Domain.Entities;

namespace Ustam.Application.Interfaces
{
    public interface IIlceService
    {
        Task<List<Ilce>> GetAllIlcelerAsync();
        Task<Ilce?> GetIlceByIdAsync(int id);
        Task<List<Ilce>> GetIlcelerByIlIdAsync(int ilId);
    }
}
