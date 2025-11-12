# Quick Reference Commands

## Initial Setup

```bash
# Clone and navigate
git clone https://github.com/Nkcush21/IbhayiPharm.git
cd IbhayiPharm

# Restore packages
dotnet restore

# Build solution
dotnet build

# Apply database migrations
cd src/IbhayiPharm.API
dotnet ef database update --project ../IbhayiPharm.Data
```

## Running the Application

```bash
# From src/IbhayiPharm.API directory
dotnet run

# With specific port
dotnet run -- --urls "https://localhost:7206"

# In development mode
dotnet run --configuration Debug

# In release mode
dotnet build -c Release
dotnet run -c Release
```

## Database Management

```bash
# Create migration
dotnet ef migrations add MigrationName --project ../IbhayiPharm.Data

# Apply all pending migrations
dotnet ef database update --project ../IbhayiPharm.Data

# Revert to previous migration
dotnet ef database update PreviousMigrationName --project ../IbhayiPharm.Data

# Remove last migration
dotnet ef migrations remove --project ../IbhayiPharm.Data

# View SQL migration script
dotnet ef migrations script --project ../IbhayiPharm.Data

# Drop database
dotnet ef database drop --project ../IbhayiPharm.Data

# List all migrations
dotnet ef migrations list --project ../IbhayiPharm.Data
```

## Building and Publishing

```bash
# Build for debug
dotnet build

# Build for release
dotnet build -c Release

# Publish to folder
dotnet publish -c Release -o ./publish

# Publish with no runtime
dotnet publish -c Release --self-contained false
```

## Testing

```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter "ClassName"

# Run with verbose output
dotnet test --verbosity detailed

# Run with code coverage
dotnet test /p:CollectCoverage=true
```

## Project Management

```bash
# Add NuGet package
dotnet add package PackageName

# Add package to specific version
dotnet add package PackageName --version 1.0.0

# Remove package
dotnet remove package PackageName

# Update package
dotnet add package PackageName --upgrade

# List outdated packages
dotnet outdated

# Clean build artifacts
dotnet clean

# List global tools
dotnet tool list -g

# Install global tool
dotnet tool install -g dotnet-ef
```

## Debugging

```bash
# Run with debugger
dotnet run --debug

# Attach to running process
dotnet debug ps  # List processes
dotnet debug attach <PID>

# View application logs
dotnet run | grep -i error

# Enable detailed logging
set ASPNETCORE_ENVIRONMENT=Development
dotnet run
```

## Code Quality

```bash
# Format code
dotnet format

# Analyze code
dotnet analyzers

# Check for security issues
dotnet list package --vulnerable

# View code statistics
find . -name "*.cs" | wc -l
```

## Docker (Future)

```bash
# Build Docker image
docker build -t ibhayipharm:latest .

# Run Docker container
docker run -p 5001:80 ibhayipharm:latest

# Stop container
docker stop container_id
```

## API Testing

### Using Postman
```bash
# Export Swagger to Postman
# Visit: https://localhost:7205/swagger/v1/swagger.json
# Import into Postman
```

### Using curl

```bash
# Register customer
curl -X POST "https://localhost:7205/api/auth/register-customer" \
  -H "Content-Type: application/json" \
  -d '{"firstName":"John","lastName":"Doe","email":"john@example.com","idNumber":"8012345678901","cellphone":"+27 82 123 4567","password":"SecurePass@123"}'

# Login
curl -X POST "https://localhost:7205/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"manager@ibhayipharmacy.com","password":"Manager@123"}'

# Get medications (requires token)
curl -X GET "https://localhost:7205/api/medications" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"

# Reset password
curl -X POST "https://localhost:7205/api/auth/reset-password" \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com"}'

# Change password
curl -X POST "https://localhost:7205/api/auth/change-password" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -d '{"currentPassword":"OldPass@123","newPassword":"NewPass@123"}'
```

### Using PowerShell

```powershell
# Login and get token
$response = Invoke-RestMethod -Uri "https://localhost:7205/api/auth/login" `
  -Method POST `
  -Headers @{"Content-Type"="application/json"} `
  -Body '{"email":"manager@ibhayipharmacy.com","password":"Manager@123"}'

$token = $response.token

# Use token in subsequent requests
Invoke-RestMethod -Uri "https://localhost:7205/api/medications" `
  -Method GET `
  -Headers @{"Authorization"="Bearer $token"}
```

## Database Connection Strings

### Local SQL Server
```
Server=.;Database=IbhayiPharmacy;Trusted_Connection=true;
```

### SQL Server Express
```
Server=.\SQLEXPRESS;Database=IbhayiPharmacy;Trusted_Connection=true;
```

### SQL Server with Authentication
```
Server=servername;Database=IbhayiPharmacy;User Id=sa;Password=password;
```

### Azure SQL Database
```
Server=tcp:servername.database.windows.net,1433;Initial Catalog=IbhayiPharmacy;Persist Security Info=False;User ID=username;Password=password;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

## Environment Variables

```bash
# Set for this session only (Windows)
set ASPNETCORE_ENVIRONMENT=Production

# Set for this session only (Linux/Mac)
export ASPNETCORE_ENVIRONMENT=Production

# Or set in launchSettings.json
# Or set in appsettings.Production.json
```

## Common Issues & Quick Fixes

```bash
# Port already in use
# Find process on port 7205
netstat -ano | findstr :7205
# Kill process (Windows)
taskkill /PID <PID> /F
# Kill process (Linux/Mac)
kill -9 <PID>

# Certificate error
dotnet dev-certs https --clean
dotnet dev-certs https --trust

# Database connection failed
# Check SQL Server is running
sqlcmd -S . -E
# Or check in Services (Windows)
Get-Service -Name MSSQLSERVER

# Migrations not applied
dotnet ef database drop --project ../IbhayiPharm.Data
dotnet ef database update --project ../IbhayiPharm.Data

# Package restore failed
dotnet nuget locals all --clear
dotnet restore
```

## Performance Monitoring

```bash
# Monitor CPU and memory usage
# Windows: Task Manager or Resource Monitor
# Linux: top, htop, or vmstat
# Mac: Activity Monitor

# Check application logs
# Windows: Event Viewer
# Linux/Mac: /var/log

# Monitor database performance
# SSMS: Activity Monitor
# Query Studio: Monitor queries
```

## Useful Visual Studio Code Extensions

```
C# (powered by OmniSharp)
C# Extensions
Entity Framework Core Power Tools
REST Client
SQL Server (mssql)
Thunder Client
```

## Git Commands

```bash
# Clone repository
git clone https://github.com/Nkcush21/IbhayiPharm.git

# Create new branch
git checkout -b feature/new-feature

# Commit changes
git add .
git commit -m "feat: add new feature"

# Push to remote
git push origin feature/new-feature

# Create pull request on GitHub
# Then merge after approval

# Update local repository
git pull origin main

# View commit history
git log --oneline -10

# View changes
git diff

# Stash changes temporarily
git stash

# Apply stashed changes
git stash pop
```

## Useful Links

- **API Documentation**: https://localhost:7205/swagger
- **SQL Server Download**: https://www.microsoft.com/sql-server
- **SQL Server Management Studio**: https://docs.microsoft.com/sql/ssms
- **.NET Documentation**: https://docs.microsoft.com/dotnet
- **Entity Framework Docs**: https://docs.microsoft.com/ef
- **GitHub Repository**: https://github.com/Nkcush21/IbhayiPharm
- **C# Documentation**: https://docs.microsoft.com/dotnet/csharp

## File Locations

```
Solution Root
├── src/
│   ├── IbhayiPharm.API/
│   │   ├── Controllers/          API endpoints
│   │   ├── Program.cs            Application setup
│   │   ├── appsettings.json      Configuration
│   │   └── Properties/
│   │       └── launchSettings.json
│   ├── IbhayiPharm.Data/
│   │   ├── PharmacyDbContext.cs  Database context
│   │   └── Migrations/           Database migrations
│   ├── IbhayiPharm.Business/
│   │   ├── Services/             Business logic
│   │   └── Security/             Auth & hashing
│   └── IbhayiPharm.Models/
│       └── Entities/             Database models
├── README.md                      Main documentation
├── SETUP_GUIDE.md                 Setup instructions
├── DEVELOPMENT.md                 Development guidelines
└── IbhayiPharm.sln               Solution file
```

## Quick Startup Checklist

- [ ] Clone repository
- [ ] Restore packages: `dotnet restore`
- [ ] Update connection string in `appsettings.json`
- [ ] Apply migrations: `dotnet ef database update --project ../IbhayiPharm.Data`
- [ ] Run application: `dotnet run`
- [ ] Access Swagger: `https://localhost:7205/swagger`
- [ ] Login with test credentials
- [ ] Test API endpoints
- [ ] Review logs for errors

---

**Last Updated**: November 2025
