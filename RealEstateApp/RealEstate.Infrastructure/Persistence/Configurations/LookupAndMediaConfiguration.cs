using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Persistence.Configurations;

public class LookupAndMediaConfiguration :
    IEntityTypeConfiguration<PropertyType>,
    IEntityTypeConfiguration<Location>,
    IEntityTypeConfiguration<PropertyImage>,
    IEntityTypeConfiguration<LegalDocument>,
    IEntityTypeConfiguration<PriceHistory>,
    IEntityTypeConfiguration<TimelineEvent>
{
    public void Configure(EntityTypeBuilder<PropertyType> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.IconClass).HasMaxLength(80);
    }

    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.Property(x => x.AreaName).HasMaxLength(120).IsRequired();
        builder.Property(x => x.City).HasMaxLength(100).IsRequired();
    }

    public void Configure(EntityTypeBuilder<PropertyImage> builder)
    {
        builder.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
        builder.HasOne(x => x.Property)
            .WithMany(p => p.Images)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<LegalDocument> builder)
    {
        builder.Property(x => x.DocumentName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.FileUrl).HasMaxLength(500);
        builder.HasOne(x => x.Property)
            .WithMany(p => p.LegalDocuments)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<PriceHistory> builder)
    {
        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.Property(x => x.PreviousPrice).HasPrecision(18, 2);
        builder.Property(x => x.ChangeNote).HasMaxLength(300);
        builder.HasOne(x => x.Property)
            .WithMany(p => p.PriceHistories)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<TimelineEvent> builder)
    {
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.ActorName).HasMaxLength(120).IsRequired();
        builder.HasOne(x => x.Property)
            .WithMany(p => p.TimelineEvents)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
