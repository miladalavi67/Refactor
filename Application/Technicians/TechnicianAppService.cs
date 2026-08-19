using System;
using System.Threading.Tasks;

namespace IKCO.AfterSales.Application.Technicians
{
    public class TechnicianAppService
    {
        public record TechnicianDto(int TechnicianId, string FullName, string PersonnelCode, string? Specialty, decimal HourlyRate, bool IsActive);
        public record CreateTechnicianDto(string FullName, string PersonnelCode, string? Specialty, decimal HourlyRate, bool IsActive);
        public record UpdateTechnicianDto(string FullName, string PersonnelCode, string? Specialty, decimal HourlyRate, bool IsActive);
    }
}
