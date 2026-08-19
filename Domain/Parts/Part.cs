using System;
using Volo.Abp.Domain.Entities;

namespace IKCO.AfterSales.Domain.Parts
{
    public class Part : Entity<Guid>
    {
        public string PartCode { get; set; } = string.Empty;
        public string PartName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int StockQty { get; set; }
        public int MinStockQty { get; set; }
        public bool IsActive { get; set; }

        public bool IsLowStock => StockQty <= MinStockQty;

        public Part()
        {
        }

        public Part(Guid id, string partCode, string partName, decimal unitPrice, int stockQty, int minStockQty, bool isActive)
        {
            Id = id;
            PartCode = partCode;
            PartName = partName;
            UnitPrice = unitPrice;
            StockQty = stockQty;
            MinStockQty = minStockQty;
            IsActive = isActive;
        }
    }
}
