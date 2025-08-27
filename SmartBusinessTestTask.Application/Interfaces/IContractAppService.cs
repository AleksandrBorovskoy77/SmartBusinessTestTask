using SmartBusinessTestTask.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Application.Interfaces
{
    public interface IContractAppService
    {
        Task<AddContractOutputDto> AddContractAsync(AddContractInputDto input);
        Task<IEnumerable<GetContractOutputDto>> GetContractsAsync();
    }
}
