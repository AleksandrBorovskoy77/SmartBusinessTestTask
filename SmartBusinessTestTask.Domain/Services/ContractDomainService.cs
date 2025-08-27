using SmartBusinessTestTask.Domain.Entities;
using SmartBusinessTestTask.Domain.Exceptions;
using SmartBusinessTestTask.Domain.Interfaces;
using SmartBusinessTestTask.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Domain.Services
{
    public class ContractDomainService : IContractDomainService
    {
        private readonly IProductionFacilityRepository _productionFacilityRepo;
        private readonly IProcessEquipmentTypeRepository _processEquipmentTypeRepo;
        private readonly IContractRepository _contractRepository;

        public ContractDomainService(IProductionFacilityRepository productionFacilityRepo, IProcessEquipmentTypeRepository processEquipmentTypeRepo, IContractRepository contractRepository)
        {
            _productionFacilityRepo = productionFacilityRepo;
            _processEquipmentTypeRepo = processEquipmentTypeRepo;
            _contractRepository = contractRepository;
        }

        public async Task<EquipmentPlacementContract> AddContractAsync(string productionFacilityCode, string processEquipmentTypeCode, int quantity)
        {
            var productionFacility = await _productionFacilityRepo.GetByCodeAsync(productionFacilityCode);
            var processEquipmentType = await _processEquipmentTypeRepo.GetByCodeAsync(processEquipmentTypeCode);

            if (productionFacility == null)
            {
                throw new ArgumentException("Entity with such a code does not exist", nameof(productionFacilityCode));
            }

            if (processEquipmentType == null)
            {
                throw new ArgumentException("Entity with such a code does not exist", nameof(processEquipmentTypeCode));
            }

            var availableArea = productionFacility.StandardArea;
            var neededArea = processEquipmentType.Area * quantity;

            if (neededArea > availableArea)
            {
                throw new AvailableAreaExceededException($"Occupied area must be less than available: {availableArea}, but was: {neededArea}");
            }

            var areaLeft = availableArea - (await _contractRepository.GetAllByFacilityCode(productionFacilityCode)).Sum(c => c.EquipmentUnits * c.ProcessEquipmentType.Area);
            
            if (areaLeft < neededArea)
            {
                throw new AvailableAreaExceededException($"Available area is less than needed area. Available: {areaLeft}, Needed: {neededArea}");
            }

            return await _contractRepository.AddAsync(productionFacilityCode, processEquipmentTypeCode, quantity);
        }
    }
}
