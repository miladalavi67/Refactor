using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IKCO.AfterSales.Application.Contracts.Parts;

namespace IKCO.AfterSales.Application.Parts
{
    public interface IPartAppService
    {
        Task<PagedResultDto<PartDto>> GetListAsync(PartListDto input);
        Task<PartDto> GetAsync(Guid id);
        Task<PartDto> CreateAsync(CreatePartDto input);
        Task UpdateAsync(Guid id, UpdatePartDto input);
        Task DeleteAsync(Guid id);
        Task<List<PartDto>> GetActiveLookupAsync();
    }
}
