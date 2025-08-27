using SmartBusinessTestTask.Domain.Entities;
using SmartBusinessTestTask.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Infrastructure.Repositories
{
    public class ProductionFacilityRepository : IProductionFacilityRepository
    {
        private SmartBusinessTestTaskDbContext _dbContext;

        public ProductionFacilityRepository(SmartBusinessTestTaskDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProductionFacility?> GetByCodeAsync(string code)
        {
            return await _dbContext.ProductionFacilities.FindAsync(code);
        }
    }
}
