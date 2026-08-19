using Microsoft.EntityFrameworkCore;
using IKCO.AfterSales.Data.Entities;

namespace IKCO.AfterSales.Data
{
    public class AfterSalesDbContext : DbContext
    {
        public AfterSalesDbContext(DbContextOptions<AfterSalesDbContext> options) : base(options) { }

        public DbSet<PartEntity> Parts => Set<PartEntity>();
        public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();
        public DbSet<VehicleEntity> Vehicles => Set<VehicleEntity>();
        public DbSet<TechnicianEntity> Technicians => Set<TechnicianEntity>();
        public DbSet<ServiceRequestEntity> ServiceRequests => Set<ServiceRequestEntity>();
        public DbSet<ServiceRequestPartEntity> ServiceRequestParts => Set<ServiceRequestPartEntity>();
        public DbSet<ServiceStatusEntity> ServiceStatuses => Set<ServiceStatusEntity>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AfterSalesDbContext).Assembly);
        }
    }
}
