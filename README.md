# URL Shortener Service

A .NET 9 Web API service that shortens long URLs and tracks analytics, similar to Bit.ly.

## Features

- ✅ Create short URLs from long ones
- ✅ Redirect short URL → original URL  
- ✅ Track number of visits per short URL
- ✅ Optional expiration date for links
- ✅ Simple Razor Pages dashboard
- ✅ Swagger API documentation
- ✅ SQLite database (configurable to PostgreSQL)

## Tech Stack

- .NET 9 Web API
- Entity Framework Core 9
- SQLite (default) / PostgreSQL (optional)
- Swagger/OpenAPI
- Razor Pages (minimal UI)

## Quick Start

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022 or VS Code

### Running the Application

1. **Clone and navigate to the project:**
   ```bash
   cd "D:\Project\Backup\backup 23 sep\URL Shortener Service"
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run --project UrlShortener
   ```

4. **Open in browser:**
   - Dashboard: https://localhost:5001/
   - Swagger API: https://localhost:5001/swagger

### Using Visual Studio

1. Open `UrlShortenerService.sln` in Visual Studio
2. Set `UrlShortener` as startup project
3. Press F5 to run with debugging

## API Endpoints

### Create Short URL
```http
POST /api/shorten
Content-Type: application/json

{
  "url": "https://example.com/very/long/url",
  "expiresAtUtc": "2024-12-31T23:59:59Z"  // optional
}
```

**Response:**
```json
{
  "code": "abc1234",
  "shortUrl": "https://localhost:5001/abc1234"
}
```

### List URLs
```http
GET /api/urls
```

**Response:**
```json
[
  {
    "id": 1,
    "originalUrl": "https://example.com/very/long/url",
    "code": "abc1234",
    "createdAtUtc": "2024-01-01T00:00:00Z",
    "expiresAtUtc": "2024-12-31T23:59:59Z",
    "visitCount": 5
  }
]
```

### Redirect
```http
GET /{code}
```
Redirects to the original URL and increments visit count.

## Configuration

### Database Provider

Edit `appsettings.json` to switch between SQLite and PostgreSQL:

**SQLite (default):**
```json
{
  "DatabaseProvider": "Sqlite",
  "ConnectionStrings": {
    "Sqlite": "Data Source=shortener.db"
  }
}
```

**PostgreSQL:**
```json
{
  "DatabaseProvider": "Postgres", 
  "ConnectionStrings": {
    "Postgres": "Host=localhost;Port=5432;Database=shortener;Username=postgres;Password=postgres"
  }
}
```

### Shortener Settings

```json
{
  "Shortener": {
    "BaseUrl": "https://localhost:5001/",
    "CodeLength": 7
  }
}
```

## Database Migrations

### Add a new migration:
```bash
dotnet ef migrations add MigrationName -p UrlShortener -s UrlShortener
```

### Update database:
```bash
dotnet ef database update -p UrlShortener -s UrlShortener
```

### Remove last migration:
```bash
dotnet ef migrations remove -p UrlShortener -s UrlShortener
```

## Project Structure

```
UrlShortener/
├── Data/
│   ├── AppDbContext.cs              # EF Core context
│   └── DesignTimeDbContextFactory.cs # Design-time factory
├── Models/
│   ├── ShortUrl.cs                  # Short URL entity
│   ├── Visit.cs                     # Visit tracking entity
│   └── UrlRequest.cs                # API request model
├── Services/
│   └── ShortCodeGenerator.cs        # URL code generation
├── Pages/
│   ├── Index.cshtml                 # Dashboard UI
│   ├── Index.cshtml.cs              # Dashboard logic
│   └── Shared/
│       └── _Layout.cshtml           # Layout template
├── Properties/
│   └── launchSettings.json          # VS launch configuration
├── Program.cs                       # Application startup
└── appsettings.json                # Configuration
```

## Testing the Application

1. **Create a short URL:**
   - Visit https://localhost:5001/
   - Enter a long URL and click "Shorten"
   - Copy the generated short URL

2. **Test redirect:**
   - Click the short URL or visit it directly
   - Should redirect to the original URL
   - Visit count should increment

3. **View analytics:**
   - Check the "Recent Links" table on the dashboard
   - Visit count shows how many times the link was accessed

4. **API testing:**
   - Visit https://localhost:5001/swagger
   - Try the `/api/shorten` and `/api/urls` endpoints

## Development Notes

- The application uses SQLite by default for easy development
- Short codes are generated using cryptographically secure random numbers
- Visit tracking includes User-Agent, Referer, and IP address
- Expired links return 404 when accessed
- The dashboard shows the 10 most recent links

## Troubleshooting

**Build errors:** Ensure .NET 9 SDK is installed
**Database errors:** Check connection strings in `appsettings.json`
**Migration errors:** Ensure EF Core tools are installed: `dotnet tool install --global dotnet-ef`
