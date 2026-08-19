using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IKCO.AfterSales.Domain.ServiceRequests;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace IKCO.AfterSales.EntityFrameworkCore.Configurations
{
    public class ServiceRequestConfig : IEntityTypeConfiguration<ServiceRequest>
    {
        public void Configure(EntityTypeBuilder<ServiceRequest> builder)
        {
            builder.ToTable(AfterSalesDbProperties.DbTablePrefix + "ServiceRequests", AfterSalesDbProperties.DbSchema);
            builder.ConfigureByConvention();
            
            builder.Property(x => x.RequestNo).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Description).HasColumnType("ntext");
            builder.Property(x => x.LaborHours).HasColumnType("decimal(18,2)");
            builder.Property(x => x.LaborCost).HasColumnType("decimal(18,2)");
            builder.Property(x => x.PartsCost).HasColumnType("decimal(18,2)");
            builder.Property(x => x.DiscountAmount).HasColumnType("decimal(18,2)");
            builder.Property(x => x.TotalCost).HasColumnType("decimal(18,2)");
        }
    }
}
