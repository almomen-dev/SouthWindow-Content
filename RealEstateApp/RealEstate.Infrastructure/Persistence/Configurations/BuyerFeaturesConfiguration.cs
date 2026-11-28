using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Domain.Entities;
using RealEstate.Infrastructure.Persistence.Identity;

namespace RealEstate.Infrastructure.Persistence.Configurations;

public class BuyerFeaturesConfiguration :
    IEntityTypeConfiguration<Favorite>,
    IEntityTypeConfiguration<Watchlist>,
    IEntityTypeConfiguration<AreaSubscription>,
    IEntityTypeConfiguration<BuyerRequirement>,
    IEntityTypeConfiguration<VisitBooking>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.Property(x => x.UserId).HasMaxLength(191).IsRequired();
        builder.HasIndex(x => new { x.UserId, x.PropertyId }).IsUnique();
        builder.HasOne(x => x.Property)
            .WithMany(p => p.Favorites)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<Watchlist> builder)
    {
        builder.Property(x => x.UserId).HasMaxLength(191).IsRequired();
        builder.Property(x => x.InitialPrice).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.UserId, x.PropertyId }).IsUnique();
        builder.HasOne(x => x.Property)
            .WithMany(p => p.Watchlists)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<AreaSubscription> builder)
    {
        builder.Property(x => x.UserId).HasMaxLength(191).IsRequired();
        builder.Property(x => x.PropertyTypeFilter).HasMaxLength(60);
        builder.Property(x => x.PriceRangeFilter).HasMaxLength(80);
        builder.HasOne(x => x.Location)
            .WithMany(l => l.AreaSubscriptions)
            .HasForeignKey(x => x.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<BuyerRequirement> builder)
    {
        builder.Property(x => x.BuyerId).HasMaxLength(191).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.MinBudget).HasPrecision(18, 2);
        builder.Property(x => x.MaxBudget).HasPrecision(18, 2);
        builder.Property(x => x.AdditionalDetails).HasMaxLength(1500);
        builder.HasOne(x => x.Location)
            .WithMany(l => l.BuyerRequirements)
            .HasForeignKey(x => x.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PropertyType)
            .WithMany(pt => pt.BuyerRequirements)
            .HasForeignKey(x => x.PropertyTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.BuyerId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<VisitBooking> builder)
    {
        builder.Property(x => x.BuyerId).HasMaxLength(191);
        builder.Property(x => x.VisitorName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.VisitorEmail).HasMaxLength(191).IsRequired();
        builder.Property(x => x.VisitorPhone).HasMaxLength(40).IsRequired();
        builder.Property(x => x.TimeSlot).HasMaxLength(50).IsRequired();
        builder.HasOne(x => x.Property)
            .WithMany(p => p.VisitBookings)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
