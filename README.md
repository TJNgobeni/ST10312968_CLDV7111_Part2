# EventEase – Venue Booking System

A full-stack ASP.NET Core MVC web application for managing venue bookings, events, and scheduling. Built for EventEase booking specialists to manage bookings on behalf of customers.

---

## Features

- **Venues** – Full CRUD with location, capacity, description, and image URL
- **Events** – Full CRUD with start/end dates and image URL
- **Bookings** – Create bookings linking a venue to an event with conflict detection
- **Double-booking prevention** – Overlapping date/venue combinations are blocked
- **Deletion protection** – Venues and events with active bookings cannot be deleted
- **Search & filter** – Filter venues, events, and bookings with live search
- **Seed data** – Sample venues, events, and a booking pre-loaded for development
- **Dashboard** – Summary stats and recent bookings at a glance

---

## Technology Stack

| Layer        | Technology                      |
|--------------|---------------------------------|
| Framework    | ASP.NET Core MVC 8.0            |
| ORM          | Entity Framework Core 8.0       |
| Local DB     | SQLite (development)            |
| Cloud DB     | Azure SQL Database (production) |
| Hosting      | Azure App Service (Linux, B1)   |
| CI/CD        | GitHub Actions                  |
| Frontend     | Bootstrap 5.3, Font Awesome 6   |
| Fonts        | Sora + Inter (Google Fonts)     |

---

## Project Structure

```
EventEase/
├── Controllers/
│   ├── HomeController.cs
│   ├── VenuesController.cs
│   ├── EventsController.cs
│   └── BookingsController.cs
├── Data/
│   └── ApplicationDbContext.cs      # EF Core context + seed data
├── Models/
│   ├── Venue.cs
│   ├── Event.cs
│   └── Booking.cs
├── Views/
│   ├── Home/         Index
│   ├── Venues/       Index, Create, Edit, Details, Delete
│   ├── Events/       Index, Create, Edit, Details, Delete
│   ├── Bookings/     Index, Create, Edit, Details, Delete
│   └── Shared/       _Layout, _ValidationScriptsPartial
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── .github/workflows/azure-deploy.yml
├── azure-deploy.ps1                 # Phase 2 Azure provisioning (Windows)
├── azure-deploy.sh                  # Phase 2 Azure provisioning (Linux/macOS)
├── appsettings.json
└── Program.cs
```

---

## Getting Started – Local Development

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- Any IDE: Visual Studio 2022, VS Code, or Rider

### Run locally

```bash
cd EventEase
dotnet restore
dotnet run
```

The app will start on `https://localhost:5001` (or `http://localhost:5000`).  
SQLite (`eventease.db`) is created automatically with seed data on first run.

---

## Phase 1 – Deploy to Azure

### Step 1 – Prerequisites

```bash
# Install Azure CLI
# https://docs.microsoft.com/en-us/cli/azure/install-azure-cli

az login
```

### Step 2 – Provision Azure Resources

**Windows (PowerShell):**
```powershell
# Edit SQL password in the script first!
.\azure-deploy.ps1
```

**Linux / macOS (Bash):**
```bash
chmod +x azure-deploy.sh
# Edit SQL password in the script first!
./azure-deploy.sh
```

This creates:
- ✅ Resource Group
- ✅ App Service Plan (B1, Linux)
- ✅ Azure Web App (.NET 8)
- ✅ Azure SQL Server (with firewall rule for Azure services)
- ✅ Azure SQL Database (Basic, with Geo-redundant backup)
- ✅ Connection string injected into Web App settings

### Step 3 – Publish & Deploy

```bash
dotnet publish EventEase/EventEase.csproj -c Release -o ./publish

az webapp deploy \
  --name eventease-webapp \
  --resource-group eventease-rg \
  --src-path ./publish
```

### Step 4 – CI/CD via GitHub Actions (recommended)

1. In the Azure Portal, go to your Web App → **Deployment Center** → **Manage publish profile** → **Download publish profile**
2. In GitHub, go to your repo → **Settings** → **Secrets and variables** → **Actions** → add `AZURE_WEBAPP_PUBLISH_PROFILE` with the downloaded XML content
3. Push to `main` – the workflow in `.github/workflows/azure-deploy.yml` will build and deploy automatically

---

## Connection Strings

| Environment | Setting                   | Value                  |
|-------------|---------------------------|------------------------|
| Development | `DefaultConnection`       | SQLite (`eventease.db`)|
| Production  | `AzureSqlConnection`      | Azure SQL (set in Azure App Service → Configuration) |

`Program.cs` automatically uses `AzureSqlConnection` when present, falling back to SQLite for local development.

---

## Double Booking Logic

The `BookingsController` checks for date overlaps using:

```csharp
bool conflict = await _context.Bookings.AnyAsync(b =>
    b.VenueId == booking.VenueId &&
    b.BookingId != booking.BookingId &&   // exclude self on Edit
    b.StartDate < booking.EndDate &&
    b.EndDate   > booking.StartDate);
```

This catches all overlap cases: full overlap, partial overlap, and containment.

---

## Deletion Protection

Both `VenuesController` and `EventsController` check for related bookings before deletion:

```csharp
if (venue.Bookings.Any())
{
    TempData["ErrorMessage"] = "Cannot delete – existing bookings.";
    return RedirectToAction(nameof(Index));
}
```

The database also enforces `DeleteBehavior.Restrict` on the foreign keys as a safety net.

---

## Future Phases

| Phase | Feature                                              |
|-------|------------------------------------------------------|
| 2     | Azure Blob Storage for real venue/event image uploads|
| 3     | Azure Active Directory authentication               |
| 3     | Role-based access (Admin vs Read-only Specialist)   |
| 3     | Email notifications via Azure Communication Services|
