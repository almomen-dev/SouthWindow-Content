using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Domain.Entities;
using RealEstate.Infrastructure.Persistence.Identity;

namespace RealEstate.Infrastructure.Persistence.Configurations;

public class CommunityAndEventsConfiguration :
    IEntityTypeConfiguration<Review>,
    IEntityTypeConfiguration<Testimonial>,
    IEntityTypeConfiguration<Inquiry>,
    IEntityTypeConfiguration<LoanEnquiry>,
    IEntityTypeConfiguration<Event>,
    IEntityTypeConfiguration<EventRegistration>,
    IEntityTypeConfiguration<DeveloperProject>,
    IEntityTypeConfiguration<ProgressUpdate>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.Property(x => x.UserId).HasMaxLength(191).IsRequired();
        builder.Property(x => x.LocationRating).HasPrecision(3, 1);
        builder.Property(x => x.ValueRating).HasPrecision(3, 1);
        builder.Property(x => x.ConditionRating).HasPrecision(3, 1);
        builder.Property(x => x.LegalRating).HasPrecision(3, 1);
        builder.Property(x => x.Comment).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.SellerReply).HasMaxLength(1500);
        builder.HasOne(x => x.Property)
            .WithMany(p => p.Reviews)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Testimonial> builder)
    {
        builder.Property(x => x.UserId).HasMaxLength(191);
        builder.Property(x => x.AuthorName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.LocationName).HasMaxLength(120).IsRequired();
        builder.Property(x => x.PropertyName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.ReviewText).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.MediaUrl).HasMaxLength(500);
        builder.Property(x => x.RejectionReason).HasMaxLength(300);
        builder.Property(x => x.AdminNotes).HasMaxLength(500);
    }

    public void Configure(EntityTypeBuilder<Inquiry> builder)
    {
        builder.Property(x => x.SellerId).HasMaxLength(191);
        builder.Property(x => x.SenderUserId).HasMaxLength(191);
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(191).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Subject).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Message).HasMaxLength(2500).IsRequired();
        builder.HasOne(x => x.Property)
            .WithMany(p => p.Inquiries)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    public void Configure(EntityTypeBuilder<LoanEnquiry> builder)
    {
        builder.Property(x => x.UserId).HasMaxLength(191);
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(191).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(40).IsRequired();
        builder.Property(x => x.LoanAmountRange).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Message).HasMaxLength(2000);
    }

    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2500).IsRequired();
        builder.Property(x => x.Location).HasMaxLength(200).IsRequired();
        builder.Property(x => x.BannerImageUrl).HasMaxLength(500);
    }

    public void Configure(EntityTypeBuilder<EventRegistration> builder)
    {
        builder.Property(x => x.UserId).HasMaxLength(191);
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(191).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(40).IsRequired();
        builder.Property(x => x.AreasOfInterest).HasMaxLength(500);
        builder.Property(x => x.RegistrationCode).HasMaxLength(40).IsRequired();
        builder.HasIndex(x => x.RegistrationCode).IsUnique();
        builder.HasOne(x => x.Event)
            .WithMany(e => e.Registrations)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<DeveloperProject> builder)
    {
        builder.Property(x => x.DeveloperUserId).HasMaxLength(191);
        builder.Property(x => x.ProjectName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.LocationName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.DeveloperName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
        builder.Property(x => x.FoundationStatus).HasMaxLength(50);
        builder.Property(x => x.StructureStatus).HasMaxLength(50);
        builder.Property(x => x.FinishingStatus).HasMaxLength(50);
        builder.Property(x => x.ExpectedHandoverText).HasMaxLength(100);
    }

    public void Configure(EntityTypeBuilder<ProgressUpdate> builder)
    {
        builder.Property(x => x.MilestoneDateText).HasMaxLength(60).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.PhotoUrl).HasMaxLength(500);
        builder.HasOne(x => x.DeveloperProject)
            .WithMany(dp => dp.Updates)
            .HasForeignKey(x => x.DeveloperProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
