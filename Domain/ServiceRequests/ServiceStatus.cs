using System;
using Volo.Abp.Domain.Entities;

namespace IKCO.AfterSales.Domain.ServiceRequests
{
    public class ServiceStatus : Entity<Guid>
    {
        public string StatusName { get; set; } = string.Empty;
        public bool IsFinal { get; set; }

        public ServiceStatus()
        {
        }
    }
}
