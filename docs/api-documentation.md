# Route and action documentation

## API type

This project is an ASP.NET Core MVC application that returns Razor views and accepts HTML form submissions. The inspected source does not define dedicated REST controllers, JSON request/response contracts, or OpenAPI/Swagger configuration. The endpoints below are MVC routes, not a REST API.

Unless noted, routes use the conventional pattern `/{controller}/{action}/{id?}` and are hosted by the same web application. MVC action parameters are bound from route, query-string, and form values according to the request and action signature. Form POSTs return redirects or views rather than a documented JSON schema.

## Customer and public routes

| Route | Method | Access | Parameters / purpose |
|---|---|---|---|
| `/` or `/Cars/Index` | GET | Public | Optional `locationId`, `category`, `pickupDate`, `returnDate`; browse/filter cars. The root route defaults to this action. |
| `/Cars/Details/{id}` | GET | Public | `id` car ID; optional rental dates; view a car. |
| `/Locations/Index` | GET | Public | Browse locations. |
| `/Home/Index` | GET | Public | Home page. |
| `/Home/Privacy` | GET | Public | Privacy page. |
| `/Account/Register` | GET, POST | Public | Render and submit registration form. POST accepts `RegisterViewModel`. |
| `/Account/Login` | GET, POST | Public | Render and submit login form; optional `returnUrl`. POST accepts `LoginViewModel`. |
| `/Account/Logout` | POST | Signed-in user | Sign out. |
| `/Account/AccessDenied` | GET | Public | Access-denied page. |
| `/Booking/Checkout` | GET, POST | Authenticated | GET accepts `carId`, optional `pickupDate`, `returnDate`; POST accepts `CheckoutViewModel`. |
| `/Booking/UploadReceipt` | GET, POST | Authenticated | GET accepts `bookingId`; POST accepts `UploadReceiptViewModel` with receipt evidence. |
| `/Booking/MyBookings` | GET | Authenticated | View bookings for the signed-in customer. |
| `/Booking/Cancel/{id}` | POST | Authenticated | `id` booking ID; request cancellation. |
| `/Reviews/Create` | GET, POST | Authenticated | GET accepts `bookingId` and `carId`; POST accepts `ReviewFormViewModel`. |

## Administrator routes

All routes in this section require the `Admin` role.

| Route | Method | Parameters / purpose |
|---|---|---|
| `/Admin/Dashboard` | GET | Administration dashboard. |
| `/AdminCars/Index` | GET | List cars. |
| `/AdminCars/Create` | GET, POST | Render or submit a car form; POST accepts `CarFormViewModel`. |
| `/AdminCars/Edit/{id}` | GET, POST | `id` car ID; render or submit edits with `CarFormViewModel`. |
| `/AdminCars/Delete/{id}` | POST | `id` car ID; soft-delete a car. |
| `/AdminLocations/Index` | GET | List locations. |
| `/AdminLocations/Create` | GET, POST | Render or submit a location form. |
| `/AdminLocations/Edit/{id}` | GET, POST | `id` location ID; render or submit edits. |
| `/AdminLocations/ToggleStatus/{id}` | POST | `id` location ID; toggle active status. |
| `/AdminBookings/Index` | GET | Optional `status` filter; list bookings. |
| `/AdminBookings/UpdateStatus/{id}` | POST | `id` booking ID and new `status`. |
| `/AdminPayments/Index` | GET | Optional `status` filter; list payment submissions. |
| `/AdminPayments/Approve/{id}` | POST | `id` payment ID; approve a receipt submission. |
| `/AdminPayments/Reject/{id}` | POST | `id` payment ID and `rejectionReason`; reject a receipt submission. |

## Route conventions and security

- The route pattern is configured in `Program.cs` as `{controller=Cars}/{action=Index}/{id?}`.
- Booking actions and review creation require an authenticated user. Administrator controllers require the `Admin` role.
- State-changing actions are implemented as form submissions; use the HTTP verb indicated by the action's `[HttpPost]` attribute where present.
- Several read actions do not declare `[HttpGet]` explicitly. Their intended use is a browser page request, but the current code does not declare a formal API verb contract for every action.
- There is no OpenAPI specification or versioned REST contract in the inspected project.

## REST API status

No REST endpoints are currently documented because none were found in the source. If a REST API is added later, document its JSON schemas, status codes, authentication scheme, and versioning separately from these MVC routes.
