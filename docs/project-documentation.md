# Car Rental Management System

## Project overview

The Car Rental Management System is a web application built to support the main steps of renting a car: browsing vehicles, selecting a location and rental period, placing a booking, and submitting payment evidence. Administrators manage the fleet, rental locations, booking status, and payment receipt review.

## Problem statement

Car rental operations involve connected information about vehicles, customers, locations, booking periods, and payments. Handling these records through separate manual processes makes it harder to keep listings current, follow booking status, and review submitted payment evidence. This project brings those tasks into one web application backed by a relational database.

## Objectives

- Provide customers with a searchable catalogue of vehicles and rental locations.
- Record booking details, rental dates, contact information, and price snapshots.
- Give customers a page to review and manage their own bookings.
- Support a traceable payment receipt submission and administrator review workflow.
- Give administrators tools to maintain vehicles and locations and manage booking and payment status.
- Store domain records and user accounts in SQL Server using Entity Framework Core and ASP.NET Core Identity.

## Main features

### Customer

- Register, sign in, and sign out.
- Browse cars, filter by location or category, and view car details.
- Submit a booking with pickup and return dates, locations, and contact details.
- View personal bookings and request cancellation.
- Upload a payment receipt and submit a review associated with a booking and car.

### Administrator

- View the administration dashboard.
- Create, edit, and soft-delete car listings.
- Create, edit, and activate or deactivate rental locations.
- Filter bookings and update booking status.
- Review payment receipts and approve or reject submissions.

## Architecture

The application follows the ASP.NET Core MVC pattern:

1. **Razor views** render the customer and administrator web pages.
2. **Controllers** handle page requests and form submissions.
3. **View models** shape data for forms and pages.
4. **Domain models** describe users, cars, locations, bookings, booking items, payments, and reviews.
5. **AppDbContext** maps the models to SQL Server through Entity Framework Core.
6. **ASP.NET Core Identity** manages sign-in and the Admin and Customer roles.

The normal route pattern is `{controller=Cars}/{action=Index}/{id?}`. The project is a server-rendered MVC application; an independent REST/JSON API was not found in the inspected source.

## Core workflows

### Booking

The customer selects a car and rental dates, submits checkout details, and can review the booking in their account. Booking and booking-item records retain the price used at booking time. Administrators can update booking status. Authenticated customers can request cancellation.

### Payment review

The customer uploads receipt evidence for a booking. The application stores receipt metadata and a file path, while an administrator reviews the submission and approves or rejects it. The inspected source defines InstaPay as the payment method; it does not implement payment gateway processing.

### Fleet administration

Administrators manage vehicles and locations. Car records have a soft-delete flag, and normal queries filter out soft-deleted cars. A car plate number has a unique filtered index for non-deleted vehicles.

## Data model summary

The principal entities are ApplicationUser, Car, Location, Booking, BookingItem, Payment, and Review. A booking belongs to a customer and has pickup and optional return locations. A booking contains booking items, each of which references a car. Payments and reviews reference a booking. Full relationships and constraints are in [the ERD notes](database/erd.md).

## Technology and requirements

- .NET 10 and ASP.NET Core MVC
- Entity Framework Core 10 with SQL Server
- ASP.NET Core Identity and role authorization
- Razor views, Bootstrap, jQuery, and unobtrusive client-side validation
- Runtime requirement: .NET 10 SDK and a SQL Server instance

See the root [README](../README.md) for setup and run instructions.

## Scope and implementation notes

- The project includes an EF Core initial migration and applies migrations during startup through the development seeder.
- Sample locations and vehicles are inserted when their tables are empty.
- The application stores receipt file metadata and a path; the inspected model does not connect to an external payment gateway.
- The project exposes MVC routes for pages and form actions, not a standalone REST API.
- Seeded demo credentials are hard-coded in the development seeder. Replace or remove them before production use.
- EF Core reports that the required `BookingItem.Car` navigation may behave unexpectedly when its related car is hidden by the global soft-delete filter. Verify booking history and item-loading behavior when a car is soft-deleted.

## Outcomes

The inspected source implements the application structure and workflows listed above. No deployment, load, usability, or test results are claimed here; these require separate execution and evaluation evidence.
