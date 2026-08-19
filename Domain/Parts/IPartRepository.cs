using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IKCO.AfterSales.Domain.Parts;

namespace IKCO.AfterSales.Domain.Parts
{
    public interface IPartRepository
    {
        Task<List<Part>> GetListAsync(string? search = null, bool? onlyLowStock = null, int skip = 0, int count = 20);
        Task<int> GetCountAsync(string? search = null, bool? onlyLowStock = null);
        Task<List<Part>> GetActiveLookupAsync();
        Task<Part> GetByPartCodeAsync(string partCode);
        Task<Part> GetByIdAsync(Guid id);
        Task<Part> AddAsync(Part entity);
        Task UpdateAsync(Part entity);
        Task DeleteAsync(Guid id);
    }
}
