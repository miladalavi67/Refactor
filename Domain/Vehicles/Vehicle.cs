using System;
using Volo.Abp.Domain.Entities;

namespace IKCO.AfterSales.Domain.Vehicles
{
    public class Vehicle : Entity<Guid>
    {
        public Guid CustomerId { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ProductionYear { get; set; }
        public string? VIN { get; set; }
        public int Mileage { get; set; }

        public Vehicle()
        {
        }
    }
}
