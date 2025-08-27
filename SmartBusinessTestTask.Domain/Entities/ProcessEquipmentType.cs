using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Domain.Entities
{
    public class ProcessEquipmentType
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public int Area { get; set; }
        public ICollection<EquipmentPlacementContract> Contracts { get; set; } = default!;
    }
}
