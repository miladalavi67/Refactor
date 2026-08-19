using System;
using Volo.Abp.Domain.Entities;

namespace IKCO.AfterSales.Domain.ServiceRequests
{
    public class ServiceRequestPart : Entity<Guid>
    {
        public Guid RequestId { get; set; }
        public Guid PartId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public ServiceRequestPart()
        {
        }
    }
}
