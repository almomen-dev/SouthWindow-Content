using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Domain.Entities;
using RealEstate.Infrastructure.Persistence.Identity;

namespace RealEstate.Infrastructure.Persistence.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(p => p.Title).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(4000).IsRequired();
        builder.Property(p => p.Address).HasMaxLength(300).IsRequired();
        builder.Property(p => p.PostalCode).HasMaxLength(20);
        builder.Property(p => p.FloorLevel).HasMaxLength(50);
        builder.Property(p => p.TotalFloors).HasMaxLength(50);
        builder.Property(p => p.SellerId).HasMaxLength(191).IsRequired();

        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.DownPayment).HasPrecision(18, 2);
        builder.Property(p => p.MonthlyRent).HasPrecision(18, 2);
        builder.Property(p => p.SecurityDeposit).HasPrecision(18, 2);
        builder.Property(p => p.SoldPrice).HasPrecision(18, 2);

        builder.Property(p => p.BrochureUrl).HasMaxLength(500);
        builder.Property(p => p.VideoOrTourUrl).HasMaxLength(500);
        builder.Property(p => p.FloorPlanUrl).HasMaxLength(500);
        builder.Property(p => p.AdminNotes).HasMaxLength(1000);
        builder.Property(p => p.RejectionReason).HasMaxLength(500);
        builder.Property(p => p.LegalFlagType).HasMaxLength(150);
        builder.Property(p => p.LegalFlagDescription).HasMaxLength(1000);

        builder.HasOne(p => p.PropertyType)
            .WithMany(pt => pt.Properties)
            .HasForeignKey(p => p.PropertyTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Location)
            .WithMany(l => l.Properties)
            .HasForeignKey(p => p.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.SellerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
