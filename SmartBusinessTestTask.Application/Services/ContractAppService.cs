using SmartBusinessTestTask.Application.Dtos;
using SmartBusinessTestTask.Application.Interfaces;
using SmartBusinessTestTask.Domain.Interfaces;
using SmartBusinessTestTask.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Application.Services
{
    public class ContractAppService : IContractAppService
    {
        private readonly IContractDomainService _domainService;
        private readonly IContractRepository _repository;
        private readonly IContractChannel _channel;

        public ContractAppService(IContractDomainService domainService, IContractRepository repository, IContractChannel channel)
        {
            _domainService = domainService;
            _repository = repository;
            _channel = channel;
        }

        public async Task<AddContractOutputDto> AddContractAsync(AddContractInputDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input), "Input cannot be null");
            }

            if (string.IsNullOrEmpty(input.ProductionFacilityCode))
            {
                throw new ArgumentException("String is null or empty", nameof(input.ProductionFacilityCode));
            }

            if (string.IsNullOrEmpty(input.ProcessEquipmentTypeCode))
            {
                throw new ArgumentException("String is null or empty", nameof(input.ProcessEquipmentTypeCode));
            }

            if (input.Quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero", nameof(input.Quantity));
            }

            var created = await _domainService.AddContractAsync(input.ProductionFacilityCode, input.ProcessEquipmentTypeCode, input.Quantity);

            _channel.Enqueue($"New contract added. Id: {created.Id}, ProductionFacilityCode: {created.ProductionFacilityCode}, ProcessEquipmentTypeCode: {created.ProcessEquipmentTypeCode}, EquipmentUnits: {created.EquipmentUnits}");

            return new AddContractOutputDto()
            {
                Id = created.Id,
                ProductionFacilityCode = created.ProductionFacilityCode,
                ProcessEquipmentTypeCode = created.ProcessEquipmentTypeCode,
                EquipmentUnits = created.EquipmentUnits,
            };
        }

        public async Task<IEnumerable<GetContractOutputDto>> GetContractsAsync()
        {
            var entities = await _repository.GetAllAsync();

            var dtos = new List<GetContractOutputDto>();

            foreach (var entity in entities)
            {
                dtos.Add(new GetContractOutputDto()
                {
                    ProductionFacilityName = entity.ProductionFacility.Name,
                    ProcessEquipmentTypeName = entity.ProcessEquipmentType.Name,
                    EquipmentQuantity = entity.EquipmentUnits
                });
            }

            return dtos;
        }
    }
}
