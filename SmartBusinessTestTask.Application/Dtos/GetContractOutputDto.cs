using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Application.Dtos
{
    public class GetContractOutputDto
    {
        public string ProductionFacilityName { get; set; } = default!;
        public string ProcessEquipmentTypeName { get; set; } = default!;
        public int EquipmentQuantity { get; set; }
    }
}
