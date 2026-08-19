using System;
using Volo.Abp.Domain.Entities;

namespace IKCO.AfterSales.Domain.Technicians
{
    public class Technician : Entity<Guid>
    {
        public string FullName { get; set; } = string.Empty;
        public string PersonnelCode { get; set; } = string.Empty;
        public string? Specialty { get; set; }
        public decimal HourlyRate { get; set; }
        public bool IsActive { get; set; }

        public Technician()
        {
        }
    }
}
