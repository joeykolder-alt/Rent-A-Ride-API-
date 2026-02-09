# Rent-A-Ride API

Production-grade, scalable, and secure REST API for a vehicle rental platform using .NET 8 and Clean Architecture.

## Requirements

- .NET 8 SDK
- PostgreSQL
- `dotnet-ef` tool (`dotnet tool install --global dotnet-ef`)

## Architecture (4 Layers)

```
src/
├── RentARide.Domain           # Entities, Enums, Interfaces (ISoftDeletable, IAuditable)
├── RentARide.Application      # DTOs, Validators, Mapster mappings, Service interfaces, ServiceResult, PaginatedList
├── RentARide.Infrastructure   # EF Core, Fluent configs, Interceptors, Services, Nager.Date, Hangfire
└── RentARide.API              # Controllers, ApiResponse<T>, GlobalExceptionHandler, JWT auth
```

## Setup

1. **Restore packages**
   ```bash
   dotnet restore
   ```

2. **Configure database** — edit `src/RentARide.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=RentARide;Username=postgres;Password=postgres"
   }
   ```

3. **Create and apply migrations**
   ```bash
   cd src/RentARide.API
   dotnet ef migrations add InitialCreate --project ../RentARide.Infrastructure --startup-project .
   dotnet ef database update --project ../RentARide.Infrastructure --startup-project .
   ```

4. **Run**
   ```bash
   cd src/RentARide.API
   dotnet run
   ```

- Swagger UI: **http://localhost:5000/swagger**
- Hangfire Dashboard: **http://localhost:5000/hangfire**

## API Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | /auth/register | Register a Customer | Public |
| POST | /auth/login | Login — returns JWT (Sub, Email, Role) | Public |
| GET | /vehicles | Browse vehicles (paginated) | Public |
| GET | /vehicles/types | Vehicle types (cached) | Public |
| POST | /vehicles | Create vehicle | Admin |
| PUT | /vehicles/{id}/price | Update price | Admin |
| DELETE | /vehicles/{id} | Soft delete vehicle | Admin |
| POST | /rentals | Book a car | Authenticated |
| GET | /rentals/my-history | Paginated rental history | Authenticated |

## Technical Features

- **Clean Architecture**: Domain, Application, Infrastructure, API
- **ApiResponse\<T\>**: Every endpoint returns a standardized wrapper
- **ServiceResult\<T\>**: Services never return HTTP ActionResults
- **IExceptionHandler**: Global exception handling middleware
- **Fluent API**: All EF Core configs via `IEntityTypeConfiguration`
- **AuditLogInterceptor**: Soft Delete (`ISoftDeletable`) + Audit Logging (`IAuditable` → `AuditLogs` table)
- **Hybrid Validation**: Data Annotations (`[Required]`, `[EmailAddress]`) + FluentValidation (`EndDate > StartDate`)
- **Mapster**: `IRegister` for mapping configs, `.ProjectToType<T>()` for query performance
- **Caching**: VehicleTypes cached via `IMemoryCache` wrapper; invalidated on Admin add/delete
- **Pagination**: `PaginatedList<VehicleDto>` for Browse Vehicles and Rental History
- **JWT**: Token contains Sub (Id), Email, Role; BCrypt password hashing
- **Nager.Date API**: Checks German public holidays (DE) via `IHttpClientFactory`; 10% surcharge if StartDate is a holiday
- **Hangfire**: Recurring job every hour — logs overdue rentals (`"Rental {Id} is overdue. User {UserId} has not returned the car."`)
- **AsNoTracking**: Used for all read-only queries
- **Async/Await**: All I/O operations are async

## Creating an Admin User

Register a user via `POST /auth/register`, then update their `Role` column to `Admin` directly in the `Users` table.
