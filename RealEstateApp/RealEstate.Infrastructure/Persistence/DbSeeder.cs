using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Enums;
using RealEstate.Infrastructure.Persistence.Identity;

namespace RealEstate.Infrastructure.Persistence;

/// <summary>
/// Seeds default roles, demo accounts, lookup tables, and sample real estate data on first run.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Seed the 3 required roles
        string[] roles = ["Admin", "Seller", "Buyer"];
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 2. Seed default Admin, Seller, and Buyer users
        var adminUser = await EnsureUserAsync(
            userManager,
            email: "admin@southwindow.com",
            fullName: "Admin User",
            phone: "+8801700000001",
            password: "Admin123!",
            role: "Admin",
            sellerType: SellerType.None,
            bio: "Platform administrator for South Window.");

        var sellerUser = await EnsureUserAsync(
            userManager,
            email: "seller@southwindow.com",
            fullName: "Md. Rahim",
            phone: "+8801711000002",
            password: "Seller123!",
            role: "Seller",
            sellerType: SellerType.DirectOwner,
            bio: "Verified property owner with 3+ years of experience across prime areas of Dhaka.");

        var buyerUser = await EnsureUserAsync(
            userManager,
            email: "buyer@southwindow.com",
            fullName: "John Doe",
            phone: "+8801711000003",
            password: "Buyer123!",
            role: "Buyer",
            sellerType: SellerType.None,
            bio: "Looking for family apartments in Dhaka.");

        // 3. Seed Property Types
        if (!await context.PropertyTypes.AnyAsync())
        {
            context.PropertyTypes.AddRange(
                new PropertyType { Name = "Apartment", IconClass = "bi-building", DisplayOrder = 1 },
                new PropertyType { Name = "Villa", IconClass = "bi-house-door", DisplayOrder = 2 },
                new PropertyType { Name = "House", IconClass = "bi-house", DisplayOrder = 3 },
                new PropertyType { Name = "Land", IconClass = "bi-geo", DisplayOrder = 4 },
                new PropertyType { Name = "Commercial Shop", IconClass = "bi-shop", DisplayOrder = 5 },
                new PropertyType { Name = "Office", IconClass = "bi-briefcase", DisplayOrder = 6 }
            );
            await context.SaveChangesAsync();
        }

        // 4. Seed Locations
        if (!await context.Locations.AnyAsync())
        {
            context.Locations.AddRange(
                new Location { AreaName = "Bashundhara", City = "Dhaka", Latitude = 23.8191, Longitude = 90.4526 },
                new Location { AreaName = "Dhanmondi", City = "Dhaka", Latitude = 23.7461, Longitude = 90.3742 },
                new Location { AreaName = "Gulshan", City = "Dhaka", Latitude = 23.7925, Longitude = 90.4078 },
                new Location { AreaName = "Uttara", City = "Dhaka", Latitude = 23.8759, Longitude = 90.3795 },
                new Location { AreaName = "Banani", City = "Dhaka", Latitude = 23.7937, Longitude = 90.4066 },
                new Location { AreaName = "Mirpur", City = "Dhaka", Latitude = 23.8223, Longitude = 90.3654 },
                new Location { AreaName = "Purbachal", City = "Dhaka", Latitude = 23.8450, Longitude = 90.5060 }
            );
            await context.SaveChangesAsync();
        }

        // 5. Seed Sample Properties
        if (!await context.Properties.AnyAsync())
        {
            var apartment = await context.PropertyTypes.FirstAsync(x => x.Name == "Apartment");
            var house = await context.PropertyTypes.FirstAsync(x => x.Name == "House");
            var villa = await context.PropertyTypes.FirstAsync(x => x.Name == "Villa");
            var shop = await context.PropertyTypes.FirstAsync(x => x.Name == "Commercial Shop");
            var land = await context.PropertyTypes.FirstAsync(x => x.Name == "Land");

            var bashundhara = await context.Locations.FirstAsync(x => x.AreaName == "Bashundhara");
            var dhanmondi = await context.Locations.FirstAsync(x => x.AreaName == "Dhanmondi");
            var gulshan = await context.Locations.FirstAsync(x => x.AreaName == "Gulshan");
            var uttara = await context.Locations.FirstAsync(x => x.AreaName == "Uttara");
            var banani = await context.Locations.FirstAsync(x => x.AreaName == "Banani");

            var properties = new List<Property>
            {
                new()
                {
                    Title = "Luxury Apartment in Bashundhara",
                    Description = "Spacious 3-bedroom luxury apartment in Block C, Bashundhara R/A with modern fittings, elevator, and 24/7 security.",
                    PropertyTypeId = apartment.Id,
                    LocationId = bashundhara.Id,
                    SellerId = sellerUser.Id,
                    ListingType = ListingType.ForSale,
                    ConditionStatus = PropertyConditionStatus.ReadyToMove,
                    Address = "House #12, Road #5, Block C, Bashundhara R/A",
                    PostalCode = "1229",
                    Bedrooms = 3,
                    Bathrooms = 2,
                    ParkingSpaces = 2,
                    SizeSqft = 1500,
                    FloorLevel = "5th Floor",
                    TotalFloors = "10",
                    HasBalcony = true,
                    HasSecurity = true,
                    HasElevator = true,
                    HasParking = true,
                    HasCctv = true,
                    Price = 12000000m,
                    PriceType = PriceType.Negotiable,
                    PaymentPlan = PaymentPlan.FullPayment,
                    ApprovalStatus = ApprovalStatus.Approved,
                    IsFeatured = true,
                    ViewsCount = 320,
                    Images = new List<PropertyImage>
                    {
                        new() { ImageUrl = "/assets/photo2.jpg", DisplayOrder = 1, IsPrimary = true },
                        new() { ImageUrl = "/assets/photo1.jpg", DisplayOrder = 2, IsPrimary = false },
                        new() { ImageUrl = "/assets/photo3.jpg", DisplayOrder = 3, IsPrimary = false }
                    },
                    LegalDocuments = new List<LegalDocument>
                    {
                        new() { DocumentName = "Title Deed", Status = DocumentStatus.Verified },
                        new() { DocumentName = "Mutation Certificate", Status = DocumentStatus.Verified },
                        new() { DocumentName = "Tax Receipt", Status = DocumentStatus.Verified },
                        new() { DocumentName = "RAJUK Approval", Status = DocumentStatus.Pending }
                    },
                    PriceHistories = new List<PriceHistory>
                    {
                        new() { Price = 8500000m, RecordedAt = new DateTime(2025, 6, 1), ChangeNote = "Initial market valuation" },
                        new() { Price = 11500000m, PreviousPrice = 8500000m, RecordedAt = new DateTime(2026, 1, 15), ChangeNote = "Post-renovation adjustment" },
                        new() { Price = 12000000m, PreviousPrice = 11500000m, RecordedAt = new DateTime(2026, 6, 1), ChangeNote = "Current asking price" }
                    },
                    TimelineEvents = new List<TimelineEvent>
                    {
                        new() { EventType = TimelineEventType.Built, Title = "Property Built", Description = "Building construction completed.", ActorName = "Developer", EventDate = new DateTime(2018, 3, 15) },
                        new() { EventType = TimelineEventType.Renovated, Title = "Property Renovated", Description = "Full interior renovation completed.", ActorName = "Owner", EventDate = new DateTime(2024, 1, 12) },
                        new() { EventType = TimelineEventType.Relisted, Title = "Listed on South Window", Description = "Listed for sale at BDT 1.2 Cr.", ActorName = "Md. Rahim", EventDate = new DateTime(2026, 6, 1) }
                    }
                },
                new()
                {
                    Title = "Family Home in Dhanmondi",
                    Description = "Well-ventilated 4-bedroom family apartment near Dhanmondi Lake with garden access and reserved parking.",
                    PropertyTypeId = house.Id,
                    LocationId = dhanmondi.Id,
                    SellerId = sellerUser.Id,
                    ListingType = ListingType.ForSale,
                    ConditionStatus = PropertyConditionStatus.ReadyToMove,
                    Address = "Road #9A, House #24, Dhanmondi",
                    PostalCode = "1209",
                    Bedrooms = 4,
                    Bathrooms = 3,
                    ParkingSpaces = 2,
                    SizeSqft = 2200,
                    FloorLevel = "3rd Floor",
                    TotalFloors = "8",
                    HasBalcony = true,
                    HasGarden = true,
                    HasSecurity = true,
                    HasElevator = true,
                    HasParking = true,
                    Price = 25000000m,
                    PriceType = PriceType.FixedPrice,
                    PaymentPlan = PaymentPlan.Installment,
                    DownPayment = 5000000m,
                    ApprovalStatus = ApprovalStatus.Approved,
                    IsFeatured = true,
                    ViewsCount = 240,
                    Images = new List<PropertyImage>
                    {
                        new() { ImageUrl = "/assets/photo3.jpg", DisplayOrder = 1, IsPrimary = true },
                        new() { ImageUrl = "/assets/home.jpg", DisplayOrder = 2, IsPrimary = false }
                    }
                },
                new()
                {
                    Title = "Commercial Shop in Gulshan",
                    Description = "Prime ground-floor commercial showroom in Gulshan Avenue, ideal for retail flagship or bank branch.",
                    PropertyTypeId = shop.Id,
                    LocationId = gulshan.Id,
                    SellerId = sellerUser.Id,
                    ListingType = ListingType.ForSale,
                    ConditionStatus = PropertyConditionStatus.ReadyToMove,
                    Address = "Plot #45, Gulshan Avenue",
                    PostalCode = "1212",
                    Bedrooms = 0,
                    Bathrooms = 2,
                    ParkingSpaces = 4,
                    SizeSqft = 2500,
                    FloorLevel = "Ground Floor",
                    TotalFloors = "12",
                    HasSecurity = true,
                    HasParking = true,
                    HasCctv = true,
                    Price = 38000000m,
                    PriceType = PriceType.Negotiable,
                    ApprovalStatus = ApprovalStatus.Approved,
                    IsFeatured = true,
                    ViewsCount = 450,
                    Images = new List<PropertyImage>
                    {
                        new() { ImageUrl = "/assets/hero2.jpg", DisplayOrder = 1, IsPrimary = true }
                    }
                },
                new()
                {
                    Title = "Rivera Villa in Uttara",
                    Description = "Independent duplex villa in Uttara Sector 7 with private lawn, rooftop terrace, and 5 bedrooms.",
                    PropertyTypeId = villa.Id,
                    LocationId = uttara.Id,
                    SellerId = sellerUser.Id,
                    ListingType = ListingType.ForSale,
                    ConditionStatus = PropertyConditionStatus.ReadyToMove,
                    Address = "Sector 7, Road #12, Uttara",
                    PostalCode = "1230",
                    Bedrooms = 5,
                    Bathrooms = 4,
                    ParkingSpaces = 3,
                    SizeSqft = 3200,
                    HasBalcony = true,
                    HasGarden = true,
                    HasPool = true,
                    HasSecurity = true,
                    IsFurnished = true,
                    Price = 42000000m,
                    ApprovalStatus = ApprovalStatus.Approved,
                    IsFeatured = true,
                    ViewsCount = 280,
                    Images = new List<PropertyImage>
                    {
                        new() { ImageUrl = "/assets/photo1.jpg", DisplayOrder = 1, IsPrimary = true }
                    }
                },
                new()
                {
                    Title = "Modern Rental Apartment in Banani",
                    Description = "Fully furnished 3-bedroom apartment in Banani Road 11 available for immediate rent.",
                    PropertyTypeId = apartment.Id,
                    LocationId = banani.Id,
                    SellerId = sellerUser.Id,
                    ListingType = ListingType.ForRent,
                    ConditionStatus = PropertyConditionStatus.ReadyToMove,
                    Address = "Road #11, Block F, Banani",
                    PostalCode = "1213",
                    Bedrooms = 3,
                    Bathrooms = 3,
                    ParkingSpaces = 1,
                    SizeSqft = 1850,
                    FloorLevel = "6th Floor",
                    TotalFloors = "9",
                    IsFurnished = true,
                    HasElevator = true,
                    HasSecurity = true,
                    Price = 85000m,
                    MonthlyRent = 85000m,
                    SecurityDeposit = 170000m,
                    ApprovalStatus = ApprovalStatus.Approved,
                    IsFeatured = true,
                    ViewsCount = 195,
                    Images = new List<PropertyImage>
                    {
                        new() { ImageUrl = "/assets/hero.jpg", DisplayOrder = 1, IsPrimary = true }
                    }
                },
                new()
                {
                    Title = "Residential Plot in Uttara Sector 15",
                    Description = "5 Katha north-facing residential plot with boundary wall and RAJUK documentation ready.",
                    PropertyTypeId = land.Id,
                    LocationId = uttara.Id,
                    SellerId = sellerUser.Id,
                    ListingType = ListingType.ForSale,
                    ConditionStatus = PropertyConditionStatus.ReadyToMove,
                    Address = "Sector 15, Avenue 3, Uttara",
                    PostalCode = "1230",
                    SizeSqft = 3600,
                    Price = 18000000m,
                    ApprovalStatus = ApprovalStatus.Pending,
                    IsFeatured = false,
                    ViewsCount = 65,
                    Images = new List<PropertyImage>
                    {
                        new() { ImageUrl = "/assets/home.jpg", DisplayOrder = 1, IsPrimary = true }
                    }
                },
                new()
                {
                    Title = "Lakeview Duplex in Gulshan",
                    Description = "Recently sold luxury duplex overlooking Gulshan Lake.",
                    PropertyTypeId = apartment.Id,
                    LocationId = gulshan.Id,
                    SellerId = sellerUser.Id,
                    ListingType = ListingType.ForSale,
                    ConditionStatus = PropertyConditionStatus.ReadyToMove,
                    Address = "Road #71, Gulshan 2",
                    PostalCode = "1212",
                    Bedrooms = 4,
                    Bathrooms = 4,
                    SizeSqft = 2400,
                    Price = 32000000m,
                    ApprovalStatus = ApprovalStatus.Approved,
                    IsSold = true,
                    SoldPrice = 31000000m,
                    SoldDate = new DateTime(2026, 7, 20),
                    ViewsCount = 510,
                    Images = new List<PropertyImage>
                    {
                        new() { ImageUrl = "/assets/photo2.jpg", DisplayOrder = 1, IsPrimary = true }
                    }
                }
            };

            context.Properties.AddRange(properties);
            await context.SaveChangesAsync();

            var firstProp = properties[0];
            context.Reviews.Add(new Review
            {
                PropertyId = firstProp.Id,
                UserId = buyerUser.Id,
                OverallRating = 5,
                LocationRating = 5.0m,
                ValueRating = 4.5m,
                ConditionRating = 5.0m,
                LegalRating = 4.5m,
                Comment = "Excellent property! The location is great and legal documents were well organized.",
                HelpfulCount = 12
            });
            await context.SaveChangesAsync();
        }

        // 6. Seed Testimonials
        if (!await context.Testimonials.AnyAsync())
        {
            context.Testimonials.AddRange(
                new Testimonial
                {
                    UserId = buyerUser.Id,
                    AuthorName = "Md. Rahim",
                    LocationName = "Bashundhara",
                    PropertyName = "Luxury Apartment in Bashundhara",
                    Rating = 5,
                    ReviewText = "South Window made finding our dream home so easy. The verified listings and direct owner badges gave us complete confidence.",
                    IsVerifiedBuyer = true,
                    ModerationStatus = ModerationStatus.Published
                },
                new Testimonial
                {
                    AuthorName = "Sultana Karim",
                    LocationName = "Dhanmondi",
                    PropertyName = "Family Home in Dhanmondi",
                    Rating = 5,
                    ReviewText = "The legal document checklist and property timeline gave me full transparency. I highly recommend South Window.",
                    IsVerifiedBuyer = true,
                    ModerationStatus = ModerationStatus.Published
                },
                new Testimonial
                {
                    AuthorName = "Md. Karim",
                    LocationName = "Uttara",
                    PropertyName = "Rivera Villa in Uttara",
                    Rating = 5,
                    ReviewText = "The area subscription alerts helped me find a property in Uttara right when it was listed!",
                    IsVerifiedBuyer = true,
                    ModerationStatus = ModerationStatus.Published
                }
            );
            await context.SaveChangesAsync();
        }

        // 7. Seed Active Event
        if (!await context.Events.AnyAsync())
        {
            context.Events.Add(new Event
            {
                Title = "China-Bangladesh Friendship Property Expo 2026",
                Description = "Quarterly flagship real estate expo featuring verified developers, home loan desks, and legal consultation.",
                Location = "ICCB, Bashundhara, Dhaka",
                EventDate = new DateTime(2026, 12, 18),
                BannerImageUrl = "/assets/hero2.jpg",
                IsActive = true
            });
            await context.SaveChangesAsync();
        }

        // 8. Seed Developer Projects
        if (!await context.DeveloperProjects.AnyAsync())
        {
            context.DeveloperProjects.AddRange(
                new DeveloperProject
                {
                    DeveloperUserId = sellerUser.Id,
                    ProjectName = "Terra Heights Building 2",
                    LocationName = "Bashundhara, Dhaka",
                    DeveloperName = "Green Earth Housing",
                    ImageUrl = "/assets/photo2.jpg",
                    Status = ProjectProgressStatus.UnderConstruction,
                    OverallProgressPercent = 65,
                    FoundationStatus = "Complete",
                    StructureStatus = "In Progress",
                    FinishingStatus = "Pending",
                    ExpectedHandoverText = "March 2027",
                    Updates = new List<ProgressUpdate>
                    {
                        new() { MilestoneDateText = "Jan 2025", Title = "Foundation Laid", Description = "Groundbreaking and piling completed.", DisplayOrder = 1 },
                        new() { MilestoneDateText = "Jun 2026", Title = "Structure Underway", Description = "8th floor slab casting finished.", DisplayOrder = 2 }
                    }
                },
                new DeveloperProject
                {
                    DeveloperUserId = sellerUser.Id,
                    ProjectName = "Royal Residences",
                    LocationName = "Dhanmondi, Dhaka",
                    DeveloperName = "Royal Properties Ltd",
                    ImageUrl = "/assets/photo3.jpg",
                    Status = ProjectProgressStatus.NearingCompletion,
                    OverallProgressPercent = 92,
                    FoundationStatus = "Complete",
                    StructureStatus = "Complete",
                    FinishingStatus = "In Progress",
                    ExpectedHandoverText = "December 2026",
                    Updates = new List<ProgressUpdate>
                    {
                        new() { MilestoneDateText = "Mar 2025", Title = "Structure Complete", Description = "All 12 floors completed.", DisplayOrder = 1 },
                        new() { MilestoneDateText = "Sep 2026", Title = "Interior Finishing", Description = "Tiles, paint, and elevator installation in progress.", DisplayOrder = 2 }
                    }
                }
            );
            await context.SaveChangesAsync();
        }
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string fullName,
        string phone,
        string password,
        string role,
        SellerType sellerType,
        string bio)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            return existing;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            PhoneNumber = phone,
            FullName = fullName,
            City = "Dhaka",
            SellerType = sellerType,
            AccountStatus = AccountStatus.Active,
            IsVerified = true,
            Bio = bio
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to seed user '{email}': {errors}");
        }

        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
