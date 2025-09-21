# Parking System Backend

A .NET 9 Clean Architecture implementation for a parking management system with real-time notifications.

## Architecture

- **Domain**: Core business entities and enums
- **Application**: Interfaces and contracts
- **Infrastructure**: EF Core, repositories, background services
- **API**: REST controllers, SignalR hub, Swagger documentation

## Features

- **Parking Slots Management**: CRUD operations for parking slots
- **Booking System**: Create/extend bookings with conflict resolution
- **Payment Processing**: Record payments for bookings
- **Fine Management**: Issue fines for violations
- **Real-time Notifications**: SignalR alerts for expiring bookings
- **Swagger Documentation**: Interactive API documentation

## Prerequisites

- .NET 9 SDK
- SQL Server (local or remote)
- Visual Studio 2022 or VS Code

## Setup

1. **Clone and navigate to Back-End folder**
   ```bash
   cd Back-End
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string** in `ParkingSystem.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=ParkingSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

4. **Run the application**
   ```bash
   dotnet run --project ParkingSystem.Api
   ```

5. **Access Swagger UI** at `http://localhost:5000`

## API Endpoints

### Slots
- `GET /api/slots` - Get all parking slots
- `GET /api/slots/available?startTimeUtc={datetime}&durationHours={int}` - Get available slots

### Bookings
- `POST /api/bookings` - Create or extend booking
- `GET /api/bookings/{id}` - Get booking by ID

### Payments
- `POST /api/payments` - Process payment

### Fines
- `POST /api/fines` - Issue fine

### SignalR Hub
- `ws://localhost:5000/hubs/notifications` - Real-time notifications

## Database

The system uses Entity Framework Core with SQL Server. Initial migration creates:
- ParkingSlots (A1-A10, B1-B10, C1-C10 across 3 levels)
- Bookings with time-based validation
- Payments linked to bookings
- Fines for violations

## Background Services

- **BookingExpiryNotifier**: Checks for expiring bookings every minute and sends SignalR notifications

## Key Features

### Booking Conflict Resolution
When a user tries to book an already occupied slot:
1. API returns 409 Conflict with existing booking details
2. Frontend shows confirmation dialog
3. User can confirm to extend existing booking
4. System extends the booking duration

### Real-time Notifications
- SignalR hub broadcasts parking expiry alerts
- Clients subscribe by vehicle plate number
- Notifications sent 10 minutes before expiry

## Development

### Adding New Features
1. Add domain entities in `ParkingSystem.Domain`
2. Create interfaces in `ParkingSystem.Application`
3. Implement in `ParkingSystem.Infrastructure`
4. Expose via controllers in `ParkingSystem.Api`

### Database Migrations
```bash
dotnet ef migrations add MigrationName -s ParkingSystem.Api -p ParkingSystem.Infrastructure
dotnet ef database update -s ParkingSystem.Api -p ParkingSystem.Infrastructure
```
