# Ibhayi Pharmacy System - Setup & Deployment Guide

## Quick Start Guide

### Step 1: Prerequisites

Before you begin, ensure you have the following installed:

- **Visual Studio 2022** (Community or Professional) OR **Visual Studio Code**
- **.NET 8.0 SDK** - Download from https://dotnet.microsoft.com/download/dotnet/8.0
- **SQL Server 2019 Express or later** - Download from https://www.microsoft.com/en-us/sql-server/sql-server-downloads
- **SQL Server Management Studio (SSMS)** - Optional but recommended
- **Git** - For version control

### Step 2: Clone the Repository

```bash
git clone https://github.com/Nkcush21/IbhayiPharm.git
cd IbhayiPharm
```

### Step 3: Database Configuration

1. Open SQL Server Management Studio or the terminal
2. Verify SQL Server is running (usually starts automatically)
3. Create the database connection string in `src/IbhayiPharm.API/appsettings.json`

**For local SQL Server:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=IbhayiPharmacy;Trusted_Connection=true;"
}
```

**For SQL Server Express:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=IbhayiPharmacy;Trusted_Connection=true;"
}
```

**For remote SQL Server:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=your_server_name;Database=IbhayiPharmacy;User Id=sa;Password=your_password;"
}
```

### Step 4: Restore Dependencies

Open PowerShell or Terminal in the project root and run:

```bash
dotnet restore
```

### Step 5: Apply Database Migrations

Navigate to the API project directory and create/update the database:

```bash
cd src/IbhayiPharm.API
dotnet ef database update --project ../IbhayiPharm.Data
```

This will:
- Create the database
- Create all tables
- Create indexes and relationships
- Seed initial test data

### Step 6: Run the Application

```bash
dotnet run
```

The API will start and be available at:
- **API**: https://localhost:7205 (or similar)
- **Swagger Documentation**: https://localhost:7205/swagger

### Step 7: Test the API

1. Open the Swagger UI at https://localhost:7205/swagger
2. You can now test all endpoints

## Testing with Sample Credentials

### Login Credentials

The system comes pre-loaded with test users:

#### Pharmacy Manager
```
Email: manager@ibhayipharmacy.com
Password: Manager@123
Role: Manager
```

#### Pharmacist 1
```
Email: thandi@ibhayipharmacy.com
Password: Temp@1234
Role: Pharmacist
Note: Must change password on first login
```

#### Pharmacist 2
```
Email: david@ibhayipharmacy.com
Password: Temp@5678
Role: Pharmacist
Note: Must change password on first login
```

#### Customer 1
```
Email: joseph.mthembu@example.com
Password: Customer@123
Role: Customer
Allergies: Paracetamol, Aspirin
```

#### Customer 2
```
Email: grace.dlamini@example.com
Password: Customer@456
Role: Customer
Allergies: Ibuprofen
```

#### Customer 3
```
Email: michael.johnson@example.com
Password: Customer@789
Role: Customer
Allergies: Cetirizine
```

### Test Data Included

The system includes sample data:

- **1 Pharmacy** with complete registration details
- **10 Medications** with various dosage forms and schedules
- **5 Active Ingredients**
- **4 Dosage Forms**
- **2 Medication Suppliers** with contact details
- **5 Doctors**
- **2 Pharmacists**
- **3 Customers** with allergies
- **Sample Prescriptions** and orders

## Testing API Endpoints

### Using Swagger UI

1. Navigate to https://localhost:7205/swagger
2. Click on any endpoint to expand it
3. Click "Try it out"
4. Enter required parameters
5. Click "Execute"

### Using Postman

1. Download Postman from https://www.postman.com/downloads/
2. Import the endpoints manually or use the Swagger JSON export
3. Set up environment variables for base URL and auth token

### Using cURL

```bash
# Login
curl -X POST "https://localhost:7205/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"manager@ibhayipharmacy.com","password":"Manager@123"}'

# Register Customer
curl -X POST "https://localhost:7205/api/auth/register-customer" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName":"John",
    "lastName":"Doe",
    "email":"john@example.com",
    "idNumber":"8012345678901",
    "cellphone":"+27 82 123 4567",
    "password":"SecurePass@123",
    "allergies":"Penicillin"
  }'
```

## Database Administration

### View Database Tables

Using SQL Server Management Studio:

1. Connect to your SQL Server instance
2. Navigate to Databases → IbhayiPharmacy
3. Expand Tables to see all tables

### Reset Database

If you need to start fresh:

```bash
cd src/IbhayiPharm.API
dotnet ef database drop --project ../IbhayiPharm.Data
dotnet ef database update --project ../IbhayiPharm.Data
```

### View Data

Using SQL Server Management Studio:
1. Right-click on a table
2. Select "Select Top 1000 Rows"

## Common Issues and Solutions

### Issue: Database Connection Failed

**Solution:**
```bash
# Verify SQL Server is running
sqlcmd -S . -E

# Check connection string in appsettings.json
# Make sure server name matches your SQL Server instance
```

### Issue: Migrations Failed

**Solution:**
```bash
# Remove last migration
dotnet ef migrations remove --project ../IbhayiPharm.Data

# Remove migrations folder if needed
rm -r Migrations

# Create fresh migration
dotnet ef migrations add InitialCreate --project ../IbhayiPharm.Data

# Apply migration
dotnet ef database update --project ../IbhayiPharm.Data
```

### Issue: Port Already in Use

**Solution:**
```bash
# Find process using port 7205
netstat -ano | findstr :7205

# Kill the process (replace PID with actual process ID)
taskkill /PID <PID> /F

# Or run on different port
dotnet run -- --urls "https://localhost:7206"
```

### Issue: HTTPS Certificate Error

**Solution:**
```bash
# Generate developer certificate
dotnet dev-certs https --clean
dotnet dev-certs https --trust

# Then restart the application
```

## Advanced Configuration

### JWT Settings

Edit `appsettings.json` to customize JWT tokens:

```json
"JwtSettings": {
  "SecretKey": "your-256-bit-secret-key-minimum-32-characters-long!!!",
  "Issuer": "IbhayiPharmacy",
  "Audience": "IbhayiPharmacyUsers",
  "ExpirationMinutes": 60
}
```

### Email Configuration

To enable email notifications, update the Email settings:

```json
"Email": {
  "SmtpHost": "smtp.gmail.com",
  "SmtpPort": 587,
  "SmtpUsername": "your-email@gmail.com",
  "SmtpPassword": "your-app-password",
  "FromEmail": "noreply@ibhayipharmacy.com",
  "FromName": "Ibhayi Pharmacy"
}
```

**For Gmail:**
1. Enable 2-Factor Authentication
2. Generate an App Password: https://myaccount.google.com/apppasswords
3. Use the app password in the configuration

### CORS Settings

Edit `Program.cs` to modify CORS policy:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});
```

## Performance Optimization

### Database Indexing

Key indexes are automatically created via migrations. To add custom indexes:

```csharp
// In PharmacyDbContext.OnModelCreating()
modelBuilder.Entity<Medication>()
    .HasIndex(m => m.Name)
    .IsUnique();
```

### Caching (Future Enhancement)

Add Redis caching for frequently accessed data:

```bash
dotnet add package StackExchange.Redis
```

## Logging and Debugging

### Enable Detailed Logging

Update `appsettings.Development.json`:

```json
"Logging": {
  "LogLevel": {
    "Default": "Debug",
    "Microsoft": "Information",
    "Microsoft.EntityFrameworkCore": "Debug"
  }
}
```

### View Logs

```bash
# Logs are output to console by default
# Watch for ERROR and WARNING messages
```

## Deployment to Production

### Before Deployment

1. Update `appsettings.json` with production settings
2. Change JWT secret key to a strong value
3. Configure production database
4. Set `ASPNETCORE_ENVIRONMENT=Production`
5. Generate new HTTPS certificate
6. Update CORS policy to specific origins

### Deploy to IIS

1. Publish the application:
```bash
dotnet publish -c Release
```

2. Configure IIS:
   - Create new application pool (.NET 8.0)
   - Create new website pointing to publish folder
   - Configure SSL certificate
   - Set application pool identity

3. Configure Windows Firewall
4. Set up database backups
5. Configure logging and monitoring

### Deploy to Azure

1. Create App Service
2. Create Azure SQL Database
3. Publish using Visual Studio or Azure DevOps
4. Configure environment variables
5. Set up Application Insights for monitoring

## Maintenance

### Regular Backups

```sql
-- Backup database
BACKUP DATABASE [IbhayiPharmacy] 
TO DISK = 'C:\Backups\IbhayiPharmacy.bak'
```

### Monitor Performance

Check database growth and indexes using SQL Server Management Studio

### Update Dependencies

```bash
dotnet outdated
dotnet add package [PackageName] --upgrade
```

## Support and Resources

- **Official Documentation**: https://docs.microsoft.com/dotnet/
- **Entity Framework Docs**: https://docs.microsoft.com/ef/
- **ASP.NET Core Docs**: https://docs.microsoft.com/aspnet/core/
- **GitHub Issues**: Report bugs and request features in the repository

## Next Steps

1. Review the main README.md for feature details
2. Explore API endpoints using Swagger
3. Test with sample data
4. Customize for your specific requirements
5. Set up production environment

---

**Last Updated**: November 2025
**Version**: 1.0.0
