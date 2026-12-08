# Database design and ERD

The database is defined by Entity Framework Core models in `Cars/Models/`, `Cars/Data/AppDbContext.cs`, and migrations in `Cars/Migrations/`. The initial migration is `20261125101345_InitialCreate`.

## Entity Relationship Diagram

```mermaid
erDiagram
    ASPNET_USERS ||--o{ BOOKINGS : places
    LOCATIONS ||--o{ CARS : hosts
    LOCATIONS ||--o{ BOOKINGS : pickup_for
    LOCATIONS o|--o{ BOOKINGS : return_for
    BOOKINGS ||--|{ BOOKING_ITEMS : contains
    CARS ||--o{ BOOKING_ITEMS : reserved_as
    BOOKINGS ||--o{ PAYMENTS : has_submissions
    BOOKINGS ||--o{ REVIEWS : reviewed_in
    ASPNET_USERS ||--o{ REVIEWS : writes
    CARS ||--o{ REVIEWS : receives
    ASPNET_USERS o|--o{ PAYMENTS : reviews_as_admin

    ASPNET_USERS {
        string Id PK
        string FullName
        string Email
        string DriverLicenseNumber
        date DateOfBirth
        datetime CreatedAt
    }
    LOCATIONS {
        int Id PK
        string City
        string PickupPoint
        bool IsActive
    }
    CARS {
        int Id PK
        int LocationId FK
        string Name
        string PlateNumber
        int Year
        string Category
        decimal PricePerDay
        string Status
        bool IsDeleted
    }
    BOOKINGS {
        int Id PK
        string Reference UK
        string UserId FK
        int PickupLocationId FK
        int ReturnLocationId FK
        date PickupDate
        date ReturnDate
        int Days
        decimal TotalAmount
        string Status
    }
    BOOKING_ITEMS {
        int Id PK
        int BookingId FK
        int CarId FK
        decimal PricePerDay
        decimal Subtotal
    }
    PAYMENTS {
        int Id PK
        int BookingId FK
        string ReviewedByUserId FK
        string Method
        decimal Amount
        string Status
        string ReceiptPath
    }
    REVIEWS {
        int Id PK
        string UserId FK
        int CarId FK
        int BookingId FK
        int Rating
        string Comment
    }
```

## Relationship notes

- A user can make multiple bookings and write multiple reviews.
- A car belongs to one location and may be referenced by multiple booking items and reviews.
- A booking belongs to a user, has a required pickup location, and may have a separate return location.
- Booking items connect bookings and cars and retain the daily price and subtotal recorded for the booking.
- A booking can have payment records and review records. The `Booking` model uses an `ICollection<Payment>`; although the `Payment` model comment says `1:1`, the collection and migration do not establish a unique one-payment-per-booking constraint.
- A review references the user, car, and booking. The model configuration creates a unique index on `(BookingId, CarId)`.
- The payment's `ReviewedByUserId` is optional and references the administrator who reviewed the submission.
- ASP.NET Core Identity adds its standard role, claim, login, and token tables in addition to `AspNetUsers`.

## Constraints and mapping

- `Booking.Reference` has a unique index.
- `Car.PlateNumber` has a unique filtered index for rows where `IsDeleted = 0`.
- Review `(BookingId, CarId)` is unique.
- Money values are configured with precision `(18,2)`.
- Car, booking, and payment enum properties are stored as strings.
- A global query filter hides soft-deleted cars.
- Several relationships use restricted delete behavior to prevent multiple cascade paths.
- EF Core reports a model-validation warning for the required `BookingItem.Car` navigation combined with the global soft-delete filter on `Car`. Verify booking-history loading when a related car has been soft-deleted.

## Schema creation

The project contains the EF Core migration and model snapshot under `Cars/Migrations/`. `DbSeeder.SeedAsync` calls `Database.MigrateAsync()` at application startup, then inserts development roles and sample records when the relevant tables are empty. Keep database connection credentials in User Secrets or environment variables rather than source control.
