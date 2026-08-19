using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IKCO.AfterSales.Domain.Customers;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace IKCO.AfterSales.EntityFrameworkCore.Configurations
{
    public class CustomerConfig : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable(AfterSalesDbProperties.DbTablePrefix + "Customers", AfterSalesDbProperties.DbSchema);
            builder.ConfigureByConvention();
            
            builder.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.NationalCode).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Mobile).HasMaxLength(20);
            builder.Property(x => x.Email).HasMaxLength(100);
        }
    }
}
