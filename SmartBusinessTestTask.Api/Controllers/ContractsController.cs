using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartBusinessTestTask.Application.Dtos;
using SmartBusinessTestTask.Application.Interfaces;

namespace SmartBusinessTestTask.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractsController : ControllerBase
    {
        private readonly IContractAppService _contractAppService;

        public ContractsController(IContractAppService contractAppService)
        {
            _contractAppService = contractAppService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contracts = await _contractAppService.GetContractsAsync();
            return Ok(contracts);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddContractInputDto input)
        {
            var created = await _contractAppService.AddContractAsync(input);
            return Ok(created);
        }

    }
}
