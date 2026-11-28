using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RealEstate.Domain.Entities;
using RealEstate.Infrastructure.Persistence.Identity;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.Infrastructure.Persistence;

/// <summary>
/// Main EF Core DbContext combining ASP.NET Core Identity and RealEstate tables.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IAppDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyImage> PropertyImages => Set<PropertyImage>();
    public DbSet<PropertyType> PropertyTypes => Set<PropertyType>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<LegalDocument> LegalDocuments => Set<LegalDocument>();
    public DbSet<PriceHistory> PriceHistories => Set<PriceHistory>();
    public DbSet<TimelineEvent> TimelineEvents => Set<TimelineEvent>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Watchlist> Watchlists => Set<Watchlist>();
    public DbSet<AreaSubscription> AreaSubscriptions => Set<AreaSubscription>();
    public DbSet<BuyerRequirement> BuyerRequirements => Set<BuyerRequirement>();
    public DbSet<Inquiry> Inquiries => Set<Inquiry>();
    public DbSet<VisitBooking> VisitBookings => Set<VisitBooking>();
    public DbSet<LoanEnquiry> LoanEnquiries => Set<LoanEnquiry>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();
    public DbSet<DeveloperProject> DeveloperProjects => Set<DeveloperProject>();
    public DbSet<ProgressUpdate> ProgressUpdates => Set<ProgressUpdate>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Keep Identity indexed keys <= 191 chars for MySQL/MariaDB utf8mb4 index compatibility.
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.Id).HasMaxLength(191);
            entity.Property(u => u.UserName).HasMaxLength(191);
            entity.Property(u => u.NormalizedUserName).HasMaxLength(191);
            entity.Property(u => u.Email).HasMaxLength(191);
            entity.Property(u => u.NormalizedEmail).HasMaxLength(191);
            entity.Property(u => u.FullName).HasMaxLength(150).IsRequired();
            entity.Property(u => u.City).HasMaxLength(100);
            entity.Property(u => u.Bio).HasMaxLength(1000);
            entity.Property(u => u.AvatarUrl).HasMaxLength(500);
            entity.Property(u => u.AvgReplyTimeText).HasMaxLength(50);
        });

        builder.Entity<IdentityRole>(entity =>
        {
            entity.Property(r => r.Id).HasMaxLength(191);
            entity.Property(r => r.Name).HasMaxLength(191);
            entity.Property(r => r.NormalizedName).HasMaxLength(191);
        });

        builder.Entity<IdentityUserLogin<string>>(entity =>
        {
            entity.Property(l => l.LoginProvider).HasMaxLength(191);
            entity.Property(l => l.ProviderKey).HasMaxLength(191);
        });

        builder.Entity<IdentityUserToken<string>>(entity =>
        {
            entity.Property(t => t.LoginProvider).HasMaxLength(191);
            entity.Property(t => t.Name).HasMaxLength(191);
        });

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
