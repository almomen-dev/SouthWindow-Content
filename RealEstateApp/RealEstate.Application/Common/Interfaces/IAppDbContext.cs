using Microsoft.EntityFrameworkCore;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces;

/// <summary>Persistence surface used by application and API features without depending on Infrastructure.</summary>
public interface IAppDbContext
{
    DbSet<Property> Properties { get; }
    DbSet<PropertyImage> PropertyImages { get; }
    DbSet<PropertyType> PropertyTypes { get; }
    DbSet<Location> Locations { get; }
    DbSet<LegalDocument> LegalDocuments { get; }
    DbSet<PriceHistory> PriceHistories { get; }
    DbSet<TimelineEvent> TimelineEvents { get; }
    DbSet<Review> Reviews { get; }
    DbSet<Testimonial> Testimonials { get; }
    DbSet<Favorite> Favorites { get; }
    DbSet<Watchlist> Watchlists { get; }
    DbSet<AreaSubscription> AreaSubscriptions { get; }
    DbSet<BuyerRequirement> BuyerRequirements { get; }
    DbSet<Inquiry> Inquiries { get; }
    DbSet<VisitBooking> VisitBookings { get; }
    DbSet<LoanEnquiry> LoanEnquiries { get; }
    DbSet<Event> Events { get; }
    DbSet<EventRegistration> EventRegistrations { get; }
    DbSet<DeveloperProject> DeveloperProjects { get; }
    DbSet<ProgressUpdate> ProgressUpdates { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
