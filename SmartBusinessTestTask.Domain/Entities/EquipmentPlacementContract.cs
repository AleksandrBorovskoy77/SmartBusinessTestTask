using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Domain.Entities
{
    public class EquipmentPlacementContract
    {
        public int Id { get; set; }
        public string ProductionFacilityCode { get; set; } = default!;
        public string ProcessEquipmentTypeCode { get; set; } = default!;
        public int EquipmentUnits { get; set; }
        public ProductionFacility ProductionFacility { get; set; } = default!;
        public ProcessEquipmentType ProcessEquipmentType { get; set; } = default!;
    }
}
