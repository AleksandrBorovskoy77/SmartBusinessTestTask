using Microsoft.EntityFrameworkCore;
using SmartBusinessTestTask.Domain.Entities;
using SmartBusinessTestTask.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Infrastructure.Repositories
{
    public class ContractRepository : IContractRepository
    {
        private SmartBusinessTestTaskDbContext _dbContext;

        public ContractRepository(SmartBusinessTestTaskDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<EquipmentPlacementContract> AddAsync(string productionFacilityCode, string processEquipmentTypeCode, int quantity)
        {
            var contract = new EquipmentPlacementContract()
            {
                ProductionFacilityCode = productionFacilityCode,
                ProcessEquipmentTypeCode = processEquipmentTypeCode,
                EquipmentUnits = quantity
            };

            await _dbContext.AddAsync(contract);
            await _dbContext.SaveChangesAsync();

            return contract;
        }

        public async Task<IEnumerable<EquipmentPlacementContract>> GetAllAsync()
        {
            return await _dbContext.EquipmentPlacementContracts
                .Include(c => c.ProductionFacility)
                .Include(c => c.ProcessEquipmentType)
                .ToListAsync();
        }

        public async Task<IEnumerable<EquipmentPlacementContract>> GetAllByFacilityCode(string code)
        {
            return await _dbContext.EquipmentPlacementContracts
                .Include(c => c.ProcessEquipmentType)
                .Where(c => c.ProductionFacilityCode == code)
                .ToListAsync();
        }
    }
}
