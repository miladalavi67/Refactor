using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IKCO.AfterSales.Domain.Technicians;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace IKCO.AfterSales.EntityFrameworkCore.Configurations
{
    public class TechnicianConfig : IEntityTypeConfiguration<Technician>
    {
        public void Configure(EntityTypeBuilder<Technician> builder)
        {
            builder.ToTable(AfterSalesDbProperties.DbTablePrefix + "Technicians", AfterSalesDbProperties.DbSchema);
            builder.ConfigureByConvention();
            
            builder.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.PersonnelCode).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Specialty).HasMaxLength(100);
            builder.Property(x => x.HourlyRate).HasColumnType("decimal(18,2)");
        }
    }
}
