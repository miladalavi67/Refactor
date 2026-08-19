using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IKCO.AfterSales.Domain.ServiceRequests;

namespace IKCO.AfterSales.Application.ServiceRequests
{
    public class ServiceRequestAppService
    {
        public record ServiceRequestDto(
            int RequestId, string RequestNo, int VehicleId, string PlateNumber, string Model,
            int CustomerId, string CustomerName, int? TechnicianId, string? TechnicianName,
            int StatusId, string StatusName, bool IsFinal,
            DateTime RequestDate, string? Description,
            decimal LaborHours, decimal LaborCost, decimal PartsCost,
            decimal DiscountAmount, decimal TotalCost,
            DateTime? CompletedDate);

        public record CreateServiceRequestDto(
            int VehicleId, int? TechnicianId, DateTime RequestDate, string? Description,
            decimal LaborHours, decimal DiscountAmount);

        public record UpdateServiceRequestDto(
            int VehicleId, int? TechnicianId, DateTime RequestDate, string? Description,
            decimal LaborHours, decimal DiscountAmount);
    }
}
