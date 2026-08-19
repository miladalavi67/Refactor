using System;
using Volo.Abp.Domain.Entities;

namespace IKCO.AfterSales.Domain.ServiceRequests
{
    public class ServiceRequest : Entity<Guid>
    {
        public string RequestNo { get; set; } = string.Empty;
        public Guid VehicleId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid? TechnicianId { get; set; }
        public Guid StatusId { get; set; }
        public bool IsFinal { get; set; }
        public DateTime RequestDate { get; set; }
        public string? Description { get; set; }
        public decimal LaborHours { get; set; }
        public decimal LaborCost { get; set; }
        public decimal PartsCost { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime? CompletedDate { get; set; }

        public ServiceRequest()
        {
        }
    }
}
