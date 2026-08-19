using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IKCO.AfterSales.Application.Parts;
using IKCO.AfterSales.Application.Contracts.Parts;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace IKCO.AfterSales.HttpApi.Controllers
{
    [ApiController]
    [Route("api/parts")]
    public class PartController : ControllerBase
    {
        private readonly IPartAppService _partAppService;

        public PartController(IPartAppService partAppService)
        {
            _partAppService = partAppService;
        }

        [HttpGet]
        public async Task<PagedResultDto<PartDto>> GetListAsync([FromQuery] PartListDto input)
        {
            return await _partAppService.GetListAsync(input);
        }

        [HttpGet("{id}")]
        public async Task<PartDto> GetAsync(Guid id)
        {
            return await _partAppService.GetAsync(id);
        }

        [HttpPost]
        public async Task<PartDto> CreateAsync([FromBody] CreatePartDto input)
        {
            return await _partAppService.CreateAsync(input);
        }

        [HttpPut("{id}")]
        public async Task UpdateAsync(Guid id, [FromBody] UpdatePartDto input)
        {
            await _partAppService.UpdateAsync(id, input);
        }

        [HttpDelete("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _partAppService.DeleteAsync(id);
        }

        [HttpGet("lookup")]
        public async Task<List<PartDto>> GetActiveLookupAsync()
        {
            return await _partAppService.GetActiveLookupAsync();
        }
    }
}
