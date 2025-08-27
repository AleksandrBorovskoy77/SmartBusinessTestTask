using SmartBusinessTestTask.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Domain.Interfaces
{
    public interface IProcessEquipmentTypeRepository
    {
        Task<ProcessEquipmentType?> GetByCodeAsync(string code);
    }
}
