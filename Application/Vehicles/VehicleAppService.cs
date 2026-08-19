using System;
using System.Threading.Tasks;

namespace IKCO.AfterSales.Application.Vehicles
{
    public class VehicleAppService
    {
        public record VehicleDto(int VehicleId, int CustomerId, string CustomerName, string PlateNumber, string Model, int ProductionYear, string? VIN, int Mileage);
        public record CreateVehicleDto(int CustomerId, string PlateNumber, string Model, int ProductionYear, string? VIN, int Mileage);
        public record UpdateVehicleDto(int CustomerId, string PlateNumber, string Model, int ProductionYear, string? VIN, int Mileage);
    }
}
