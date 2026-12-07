# DriveNow

DriveNow is a responsive car-rental management application built with a
Blazor Web App on .NET 10. It provides a professional workflow for managing
fleet vehicles, customer bookings, and rental locations through three REST
APIs.

## Features

- Administrator login and logout
- Protected dashboard, cars, bookings, and locations routes
- Live dashboard statistics and fleet availability
- Full car CRUD with search and availability filtering
- Booking creation, listing, deletion, date validation, and overlap prevention
- Booking cost calculator
- Read-only rental-location directory with search and details
- Automatic visual handling of vehicles with active bookings
- Data annotations, `EditForm`, `ValidationMessage`, and validation summaries
- Reusable navigation, search, dashboard, alert, loading, empty-state, and
  confirmation components
- Friendly 409, 400, 404, timeout, and API-connectivity messages
- Responsive Bootstrap-based interface

## Technology

- .NET 10
- Blazor Web App with Interactive Server rendering
- Razor components
- Bootstrap 5
- `HttpClientFactory`
- Custom `AuthenticationStateProvider`
- Dependency injection
- Cars, Bookings, and Locations REST APIs

## Demo Account

| Field | Value |
| --- | --- |
| Username | `admin` |
| Password | `DriveNow123!` |

This is intentionally a course/demo account. Production authentication would
need an identity store and a server-issued authentication cookie or token.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Internet access for the DriveNow APIs
- A modern web browser

## Setup and Run

```bash
git clone <your-private-github-repository-url>
cd DriveNow
dotnet restore
dotnet run
```

Open the HTTP or HTTPS address shown in the terminal, then sign in with the
demo account above. The provided launch settings default to
`http://localhost:5078`.

To verify a clean compilation:

```bash
dotnet build --nologo
```

## API Integration

The service layer centralizes all communication:

| Service | Endpoint |
| --- | --- |
| `CarService` | `https://egolance.com/api/cars` |
| `BookingService` | `https://egolance.com/api/bookings` |
| `LocationService` | `https://egolance.com/api/locations` |

The live bookings and locations API fields differ from the assignment model
names. `BookingService` and `LocationService` adapt those DTOs so components
continue to use the required `Booking` and `Location` models.

The supplied development API currently presents a certificate whose host name
does not match `egolance.com`. DriveNow permits that certificate only when
`ASPNETCORE_ENVIRONMENT=Development`; production builds retain normal TLS
certificate validation.

## Application Structure

```text
Components/
  Layout/        Navigation and application shell
  Pages/         Login, dashboard, cars, bookings, and locations
  Shared/        Reusable UI components
Models/          Validated domain models
Services/        Auth, API, and shared application state services
wwwroot/         Bootstrap theme overrides and static assets
docs/screenshots Application screenshots
```

## Key Workflows

### Manage cars

1. Open **Cars**.
2. Search or filter to the required vehicle.
3. Choose **Add car** or **Edit**.
4. Complete the validated form.
5. Confirm deletion through the reusable confirmation dialog.

A car deletion conflict caused by active rental data is shown as a friendly
message rather than an unhandled exception.

### Create a booking

1. Open **Bookings**.
2. Choose **New booking**.
3. Select a car and enter a customer, pickup date, and return date.
4. Review the calculated cost.
5. Create the booking.

The client prevents past dates, invalid date ranges, missing vehicles, and
overlapping rentals. The API's `409 Conflict` response is also handled.

### Browse locations

1. Open **Locations**.
2. Search by branch, city, or county.
3. Select **View location details**.

Location creation, editing, and deletion are intentionally not implemented.

## Screenshots

### Sign-in experience

![DriveNow sign-in](docs/screenshots/login.png)

### Fleet dashboard

![DriveNow dashboard](docs/screenshots/dashboard.png)

## Author

Weszs (`@Weszs`)

Full Stack Development 1 – DriveNow project

## Viva Topics

The implementation can be demonstrated by tracing:

1. protected routing and authentication state;
2. `EventCallback` use in reusable components;
3. typed `HttpClient` requests and API DTO normalization;
4. client and server error handling;
5. car CRUD and booking conflict prevention;
6. shared state updates after successful mutations; and
7. responsive component and Bootstrap styling decisions.
