using SmartBusinessTestTask.Domain.Entities;
using SmartBusinessTestTask.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Infrastructure.Repositories
{
    public class ProcessEquipmentTypeRepository : IProcessEquipmentTypeRepository
    {
        private SmartBusinessTestTaskDbContext _dbContext;

        public ProcessEquipmentTypeRepository(SmartBusinessTestTaskDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProcessEquipmentType?> GetByCodeAsync(string code)
        {
            return await _dbContext.ProcessEquipmentTypes.FindAsync(code);
        }
    }
}
