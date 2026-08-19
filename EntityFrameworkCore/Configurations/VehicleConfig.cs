using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IKCO.AfterSales.Domain.Vehicles;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace IKCO.AfterSales.EntityFrameworkCore.Configurations
{
    public class VehicleConfig : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            builder.ToTable(AfterSalesDbProperties.DbTablePrefix + "Vehicles", AfterSalesDbProperties.DbSchema);
            builder.ConfigureByConvention();
            
            builder.Property(x => x.PlateNumber).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Model).HasMaxLength(100).IsRequired();
            builder.Property(x => x.VIN).HasMaxLength(50);
        }
    }
}
