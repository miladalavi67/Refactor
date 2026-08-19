using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IKCO.AfterSales.Domain.Parts;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace IKCO.AfterSales.EntityFrameworkCore.Configurations
{
    public class PartConfig : IEntityTypeConfiguration<Part>
    {
        public void Configure(EntityTypeBuilder<Part> builder)
        {
            builder.ToTable(AfterSalesDbProperties.DbTablePrefix + "Parts", AfterSalesDbProperties.DbSchema);
            
            builder.ConfigureByConvention();
            
            builder.Property(x => x.PartCode)
                .HasMaxLength(20)
                .IsRequired();
            
            builder.Property(x => x.PartName)
                .HasMaxLength(100)
                .IsRequired();
            
            builder.Property(x => x.UnitPrice)
                .HasColumnType("decimal(18,2)");
            
            builder.HasIndex(x => x.PartCode)
                .IsUnique();
        }
    }
}
