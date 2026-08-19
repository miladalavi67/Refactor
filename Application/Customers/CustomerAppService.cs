using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IKCO.AfterSales.Domain.Customers;

namespace IKCO.AfterSales.Application.Customers
{
    public class CustomerAppService
    {
        public async Task<List<CustomerDto>> GetListAsync(string? search = null, bool? onlyActive = null, int page = 0, int pageSize = 20)
        {
            // Will be implemented with EF Core repository
            return new List<CustomerDto>();
        }

        public record CustomerDto(int CustomerId, string FullName, string NationalCode, string Mobile, string? Email, string? City, string? Address, bool IsActive, int VehicleCount);
        public record CreateCustomerDto(string FullName, string NationalCode, string Mobile, string? Email, string? City, string? Address, bool IsActive);
        public record UpdateCustomerDto(string FullName, string NationalCode, string Mobile, string? Email, string? City, string? Address, bool IsActive);
    }
}
