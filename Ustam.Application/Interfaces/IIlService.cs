using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ustam.Domain.Entities;

namespace Ustam.Application.Interfaces
{
    public interface IIlService
    {
        Task<List<Il>> GetAllIllerAsync();
        Task<Il?> GetIlByIdAsync(int id);
    }
}
