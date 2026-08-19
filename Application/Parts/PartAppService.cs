using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IKCO.AfterSales.Application.Contracts.Parts;
using IKCO.AfterSales.Domain.Parts;

namespace IKCO.AfterSales.Application.Parts
{
    public class PartAppService : IPartAppService
    {
        private readonly IPartRepository _partRepository;

        public PartAppService(IPartRepository partRepository)
        {
            _partRepository = partRepository;
        }

        public async Task<PagedResultDto<PartDto>> GetListAsync(PartListDto input)
        {
            var parts = await _partRepository.GetListAsync(input.Search, input.OnlyLowStock, input.SkipCount, input.MaxResultCount);
            var totalCount = await _partRepository.GetCountAsync(input.Search, input.OnlyLowStock);
            
            return new PagedResultDto<PartDto>(
                totalCount,
                parts.ConvertAll(MapToDto)
            );
        }

        public async Task<PartDto> GetAsync(Guid id)
        {
            var part = await _partRepository.GetByIdAsync(id);
            if (part == null)
                throw new Exception("Part not found");
            
            return MapToDto(part);
        }

        public async Task<PartDto> CreateAsync(CreatePartDto input)
        {
            var part = new Part
            {
                PartCode = input.PartCode,
                PartName = input.PartName,
                UnitPrice = input.UnitPrice,
                StockQty = input.StockQty,
                MinStockQty = input.MinStockQty,
                IsActive = input.IsActive
            };
            
            await _partRepository.AddAsync(part);
            return MapToDto(part);
        }

        public async Task UpdateAsync(Guid id, UpdatePartDto input)
        {
            var part = await _partRepository.GetByIdAsync(id);
            if (part == null)
                throw new Exception("Part not found");
            
            part.PartCode = input.PartCode;
            part.PartName = input.PartName;
            part.UnitPrice = input.UnitPrice;
            part.StockQty = input.StockQty;
            part.MinStockQty = input.MinStockQty;
            part.IsActive = input.IsActive;
            
            await _partRepository.UpdateAsync(part);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _partRepository.DeleteAsync(id);
        }

        public async Task<List<PartDto>> GetActiveLookupAsync()
        {
            var parts = await _partRepository.GetActiveLookupAsync();
            return parts.ConvertAll(MapToDto);
        }

        private static PartDto MapToDto(Part part) => new PartDto
        {
            Id = part.Id,
            PartCode = part.PartCode,
            PartName = part.PartName,
            UnitPrice = part.UnitPrice,
            StockQty = part.StockQty,
            MinStockQty = part.MinStockQty,
            IsActive = part.IsActive
        };
    }
}
