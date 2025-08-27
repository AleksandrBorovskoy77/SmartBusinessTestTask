using SmartBusinessTestTask.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Infrastructure.Repositories.Interfaces
{
    public interface IContractRepository
    {
        Task<EquipmentPlacementContract> AddAsync(string productionFacilityCode, string processEquipmentTypeCode, int quantity);
        Task<IEnumerable<EquipmentPlacementContract>> GetAllAsync();
        Task<IEnumerable<EquipmentPlacementContract>> GetAllByFacilityCode(string code);
    }
}
