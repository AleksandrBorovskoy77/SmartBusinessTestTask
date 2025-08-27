using SmartBusinessTestTask.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Infrastructure.Repositories.Interfaces
{
    public interface IProductionFacilityRepository
    {
        Task<ProductionFacility?> GetByCodeAsync(string code);
    }
}
