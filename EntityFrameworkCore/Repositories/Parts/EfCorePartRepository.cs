using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using IKCO.AfterSales.Domain.Parts;
using Microsoft.EntityFrameworkCore;

namespace IKCO.AfterSales.EntityFrameworkCore.Repositories.Parts
{
    public class EfCorePartRepository : IPartRepository
    {
        private readonly AfterSalesDbContext _dbContext;

        public EfCorePartRepository(AfterSalesDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<Part>> GetListAsync(string? search = null, bool? onlyLowStock = null, int skip = 0, int count = 20)
        {
            var query = _dbContext.Parts.AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.PartCode.Contains(search) || p.PartName.Contains(search));
            
            if (onlyLowStock == true)
                query = query.Where(p => p.StockQty <= p.MinStockQty);
            
            return query
                .OrderBy(p => p.PartCode)
                .Skip(skip)
                .Take(count)
                .ToListAsync();
        }

        public Task<int> GetCountAsync(string? search = null, bool? onlyLowStock = null)
        {
            var query = _dbContext.Parts.AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.PartCode.Contains(search) || p.PartName.Contains(search));
            
            if (onlyLowStock == true)
                query = query.Where(p => p.StockQty <= p.MinStockQty);
            
            return query.CountAsync();
        }

        public Task<List<Part>> GetActiveLookupAsync()
        {
            return _dbContext.Parts
                .Where(p => p.IsActive)
                .OrderBy(p => p.PartCode)
                .ToListAsync();
        }

        public async Task<Part?> GetByPartCodeAsync(string partCode)
        {
            return await _dbContext.Parts.FirstOrDefaultAsync(p => p.PartCode == partCode);
        }

        public async Task<Part?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Parts.FindAsync(id);
        }

        public async Task<Part> AddAsync(Part entity)
        {
            _dbContext.Parts.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(Part entity)
        {
            _dbContext.Parts.Update(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _dbContext.Parts.FindAsync(id);
            if (entity != null)
            {
                _dbContext.Parts.Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
