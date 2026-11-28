# South Window Real Estate

ASP.NET Core 10 solution following the ExpertOP clean architecture reference:

- `RealEstate.Domain`: entities and enums with no project dependencies.
- `RealEstate.Application`: feature folders (`Auth`, `Properties`, `Buyer`, `Seller`, `Admin`, `Events`, `Testimonials`, `Dashboard`) contain their DTOs; every handler is grouped in the single `Handlers` folder; all interfaces, including `IAppDbContext`, are directly in `Common/Interfaces`. `DependencyInjection.cs` registers the handlers.
- `RealEstate.Infrastructure`: EF Core context, entity configurations and migrations under `Persistence`, plus Identity, repositories and file storage. Its `DependencyInjection.cs` supplies persistence and external service implementations.
- `RealEstate.API`: controllers and API composition root; it calls `AddApplication()` and `AddInfrastructure()`.
- `RealEstate.Web`: MVC frontend calling the API through `ApiClient`, with no direct database access.

The buyer, seller, and admin dashboard cards retain their existing markup and now load headline counts from database-backed API responses.

## Run locally

1. Start a compatible MySQL/MariaDB server and create the database named `RealEstateDb`.
2. Set local values in the ignored `RealEstate.API/appsettings.Development.json` for `ConnectionStrings:DefaultConnection` and `JwtSettings`.
3. Apply the checked-in EF Core migration with `dotnet ef database update --project RealEstate.Infrastructure --startup-project RealEstate.API`.
4. Run the API and Web projects. The API Swagger page is `/swagger` in Development. The API and MVC Web use separate ports; configure `RealEstate.Web/appsettings.Development.json` `ApiSettings:BaseUrl` to the API URL.

Production configuration must be supplied through environment variables or a secret store. Required values are `ConnectionStrings__DefaultConnection`, `JwtSettings__SecretKey` (at least 32 characters), `JwtSettings__Issuer`, and `JwtSettings__Audience`. The API does not run the demo seeder outside Development.

For deployment, host the MVC Web app and API at reachable HTTPS URLs and set `ApiSettings__BaseUrl` on the Web app to the API's base URL (for example, `https://api.example.com/`). The Web app intentionally uses localhost for the API only in Development and will fail fast in Production if this setting is missing. Once the deployed Web URL is public, it can be opened from mobile browsers; do not use `localhost` as the phone URL because it points to the phone itself. The shared layout includes a mobile viewport and the homepage search, navigation, listing cards, and dashboard layouts adapt to narrow screens.

## API surface

| Area | Routes |
| --- | --- |
| Authentication | `POST /api/auth/register`, `login`, `refresh`, `revoke`, `forgot-password`, `reset-password` |
| Public listings | `GET /api/properties` (filters and paging), `GET /api/properties/{id}`, `GET /api/public/home` |
| Lookups and reviews | `GET /api/lookups/property-types`, `GET /api/lookups/locations`, read/create reviews under `/api/properties/{id}/reviews` |
| Seller listings | Authenticated seller `POST /api/properties`, `PUT/DELETE /api/properties/{id}`, image upload/delete under `/api/properties/{id}/images` |
| Buyer | `GET /api/buyer/dashboard`, favorites, watchlist, requirements, visits, area alerts; create/delete actions under those resources |
| Seller | `GET /api/seller/dashboard`, properties, inquiries, visits, profile, developer projects; profile, visit-status, and project-update actions |
| Administration | Admin dashboard, property moderation, user listing and account status at `/api/admin` |
| Events | Public list/details/registration and admin event creation at `/api/events` |
| Testimonials | Public published list, authenticated submission, and admin moderation at `/api/testimonials` |
| Inquiries | `POST /api/inquiries` (anonymous or authenticated) |
| Loan enquiries | `POST /api/loan-enquiries` |

Bearer access tokens are short lived. A rotating refresh token is persisted through the existing ASP.NET Core Identity user-token table, returned on register/login, and revoked at logout by the MVC app. The MVC cookie refreshes its API token when needed.

Password reset token delivery is not configured because the project has no email sender credentials/provider. In Development, `forgot-password` returns the token so the reset endpoint can be exercised locally; production always returns a generic response and requires an email provider to deliver the generated token.

## Current database state

The project includes an initial migration. A running MySQL/MariaDB instance is required for data-backed pages and API requests; database availability is checked at runtime rather than substituting mock records.
