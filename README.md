# Car Rental Management System

An ASP.NET Core MVC web application for browsing rental cars, making bookings, submitting payment receipts, and administering the fleet and booking workflow.

## Features

- Customer registration, sign-in, and role-based access using ASP.NET Core Identity.
- Car catalogue with location and category filters, availability dates, and car details.
- Booking checkout, customer booking history, and booking cancellation.
- InstaPay receipt upload for a booking, with administrator review and approval or rejection.
- Administrator dashboard for managing cars, locations, bookings, and payment reviews.
- Customer reviews associated with a car and booking.
- SQL Server persistence through Entity Framework Core migrations.

## Technology

- .NET 10 / ASP.NET Core MVC with Razor views
- Entity Framework Core 10 and SQL Server
- ASP.NET Core Identity
- Bootstrap, jQuery, and client-side validation assets

The current application uses MVC page and form routes. It does not expose a separate REST/JSON API. See [the route documentation](docs/api-documentation.md).

## Repository layout

```text
Cars.slnx
Cars/
  Controllers/       MVC page and form actions
  Data/              EF Core context and development seeder
  Migrations/        Database schema migrations and model snapshot
  Models/            Domain and Identity models
  ViewModels/        Form and page models
  Views/             Razor pages
  wwwroot/           CSS, JavaScript, and static assets
docs/
  api-documentation.md
  database/erd.md
  project-documentation.md
  project-documentation.pdf
presentation/
  Car-Rental-Management-System-Presentation.pptx
```

## Requirements

- .NET 10 SDK
- SQL Server (LocalDB, SQL Server Express, or a reachable SQL Server instance)
- Visual Studio 2022 with the ASP.NET and web development workload, or the .NET CLI

## Run locally

1. Clone the repository and open `Cars.slnx` (or `Cars/Cars.csproj`).
2. Configure the connection string named `conString`. From the project directory, the .NET User Secrets option is:

   ```powershell
   cd Cars
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:conString" "Server=(localdb)\MSSQLLocalDB;Database=CarRentalDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```

   Alternatively, set the environment variable `ConnectionStrings__conString` to a connection string for your SQL Server instance. Do not commit production credentials.

3. Restore and run:

   ```powershell
   dotnet restore Cars.slnx
   dotnet run --project Cars/Cars.csproj
   ```

   The development launch profile uses `http://localhost:5083` and `https://localhost:7161`.

On startup, `DbSeeder` applies pending migrations and inserts development roles, sample locations, and sample cars. The seeder also contains fixed demo account credentials (`admin@cars.com` / `Admin@123` and `user@cars.com` / `User@123`). These credentials are for local demonstration only; remove or replace the fixed credentials before deploying or publishing them as usable accounts.

## Database

EF Core migrations are in `Cars/Migrations/`. The application currently applies migrations at startup. The Entity Relationship Diagram and schema notes are in [docs/database/erd.md](docs/database/erd.md).

## Documentation

- [Project overview and scope](docs/project-documentation.md)
- [Project documentation PDF](docs/project-documentation.pdf)
- [MVC routes and form actions](docs/api-documentation.md)
- [Database ERD and migration notes](docs/database/erd.md)
- [Final project presentation](presentation/Car-Rental-Management-System-Presentation.pptx)

## Repository hygiene

The `.gitignore` excludes local build output, Visual Studio state, development settings, and uploaded payment receipts. The project folder may already contain receipt images from local testing; review them and remove them from Git history if they were previously committed. Do not publish real customer or payment data.

## Current scope note

The `PaymentMethod` model currently supports InstaPay receipt submission and manual administrator review. Online payment gateway processing and a standalone REST API are not present in the inspected source.
