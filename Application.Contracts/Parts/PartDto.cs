using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace IKCO.AfterSales.Application.Contracts.Parts
{
    public class PartDto : AuditedEntityDto<Guid>
    {
        public string PartCode { get; set; } = string.Empty;
        public string PartName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int StockQty { get; set; }
        public int MinStockQty { get; set; }
        public bool IsActive { get; set; }
        public bool IsLowStock => StockQty <= MinStockQty;
    }

    public class PartListDto : PagedAndSortedResultRequestDto
    {
        public string? Search { get; set; }
        public bool? OnlyLowStock { get; set; }
    }

    public class CreatePartDto
    {
        public string PartCode { get; set; } = string.Empty;
        public string PartName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int StockQty { get; set; }
        public int MinStockQty { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdatePartDto
    {
        public string PartCode { get; set; } = string.Empty;
        public string PartName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int StockQty { get; set; }
        public int MinStockQty { get; set; }
        public bool IsActive { get; set; }
    }

    public class PagedResultDto<T>
    {
        public int TotalCount { get; set; }
        public List<T> Items { get; set; } = new List<T>();

        public PagedResultDto(int totalCount, List<T> items)
        {
            TotalCount = totalCount;
            Items = items;
        }
    }
}
