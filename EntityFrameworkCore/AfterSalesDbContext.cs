using Microsoft.EntityFrameworkCore;
using IKCO.AfterSales.Domain.Parts;
using IKCO.AfterSales.Domain.Customers;
using IKCO.AfterSales.Domain.Vehicles;
using IKCO.AfterSales.Domain.Technicians;
using IKCO.AfterSales.Domain.ServiceRequests;
using Volo.Abp.EntityFrameworkCore;

namespace IKCO.AfterSales.EntityFrameworkCore
{
    public class AfterSalesDbContext : AbpDbContext<AfterSalesDbContext>
    {
        public AfterSalesDbContext(DbContextOptions<AfterSalesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Part> Parts => Set<Part>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Technician> Technicians => Set<Technician>();
        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
        public DbSet<ServiceRequestPart> ServiceRequestParts => Set<ServiceRequestPart>();
        public DbSet<ServiceStatus> ServiceStatuses => Set<ServiceStatus>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AfterSalesDbContext).Assembly);
        }
    }
}
