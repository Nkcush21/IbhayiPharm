# Ibhayi Pharmacy Management System

A comprehensive web-based prescription management system for Ibhayi Pharmacy in Nelson Mandela Bay. The system allows staff to manage prescriptions, dispense medications, track stock levels, and enables customers to upload prescriptions and order medications.

## Project Overview

The system supports three types of users:
- **Pharmacy Manager**: Manages pharmacy details, inventory, suppliers, and stock
- **Pharmacist**: Loads and dispenses prescriptions, manages patient allergies
- **Customer**: Uploads prescriptions, orders medications, manages repeats

## Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: Microsoft SQL Server
- **ORM**: Entity Framework Core 8.0
- **Authentication**: JWT Bearer Tokens
- **Documentation**: Swagger/OpenAPI
- **Language**: C# 12

## Project Structure

```
IbhayiPharm/
├── src/
│   ├── IbhayiPharm.Models/          # Data models and entities
│   │   └── Entities/
│   ├── IbhayiPharm.Data/            # Database context and migrations
│   │   └── PharmacyDbContext.cs
│   ├── IbhayiPharm.Business/        # Business logic and services
│   │   ├── Security/
│   │   │   ├── PasswordHasher.cs
│   │   │   └── TokenService.cs
│   │   └── Services/
│   │       ├── AuthenticationService.cs
│   │       ├── PharmacyManagerService.cs
│   │       ├── PharmacistService.cs
│   │       ├── CustomerService.cs
│   │       └── EmailService.cs
│   └── IbhayiPharm.API/             # API controllers and configuration
│       ├── Controllers/
│       ├── Program.cs
│       └── appsettings.json
└── README.md
```

## Database Schema

### Core Entities

#### User Management
- **User** (Base class)
  - Customer
  - Pharmacist
  - PharmacyManager

#### Pharmacy Configuration
- **Pharmacy**: Stores pharmacy details and responsible pharmacist
- **ActiveIngredient**: Available active ingredients
- **DosageForm**: Medication dosage forms (tablets, capsules, etc.)
- **MedicationSupplier**: Supplier information
- **Doctor**: Doctor details for prescriptions

#### Medication & Inventory
- **Medication**: Individual medication products with pricing and stock levels
- **MedicationIngredient**: Links medications to active ingredients with strength

#### Prescription Management
- **Prescription**: Customer prescriptions with PDF storage
- **PrescriptionMedication**: Individual medications within a prescription
- **Dispensing**: Tracks when medications are dispensed

#### Orders
- **Order**: Customer orders for prescriptions
- **OrderItem**: Links orders to prescriptions
- **MedicationOrder**: Stock orders from suppliers
- **MedicationOrderItem**: Individual medications in stock orders

## Setup Instructions

### Prerequisites

- .NET 8.0 SDK or later
- SQL Server 2019 or later (or SQL Server Express)
- Visual Studio 2022 or VS Code with C# extensions

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/Nkcush21/IbhayiPharm.git
   cd IbhayiPharm
   ```

2. **Configure the database connection**
   - Edit `src/IbhayiPharm.API/appsettings.json`
   - Update the `ConnectionStrings:DefaultConnection` with your SQL Server instance

3. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

4. **Apply database migrations**
   ```bash
   cd src/IbhayiPharm.API
   dotnet ef database update
   ```

5. **Load test data** (optional)
   ```bash
   # Run the data seeding script
   # See "Test Data" section below
   ```

6. **Run the application**
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:5001`
Swagger documentation: `https://localhost:5001/swagger`

## Features

### Pharmacy Manager Features

1. **Pharmacy Management**
   - View and update pharmacy details
   - Set responsible pharmacist
   - Manage pharmacy registration information

2. **Master Data Management**
   - Manage active ingredients
   - Manage dosage forms
   - Manage medication suppliers
   - Manage medications with pricing and stock
   - Manage doctor records

3. **Staff Management**
   - Create and manage pharmacist users
   - Auto-generate temporary passwords
   - Force password change on first login

4. **Inventory Management**
   - View stock levels
   - Update stock quantities
   - Identify medications near reorder level (within 10 units)
   - Generate PDF stock reports

5. **Supplier Management**
   - Place medication orders
   - Track order status
   - Receive orders and update stock
   - Automatic email notifications to suppliers

### Pharmacist Features

1. **Prescription Loading**
   - Upload prescription PDFs
   - Link to customer and doctor
   - Add medication details (quantity, instructions, repeats)
   - Create doctors if not in system

2. **Medication Dispensing**
   - Dispense individual medications
   - Dispense entire prescriptions
   - Automatic allergy alerts
   - Stock level validation
   - Repeat count validation

3. **Reporting**
   - Generate dispensing reports by date range
   - Group by patient, medication, or schedule
   - Export as PDF

### Customer Features

1. **Account Management**
   - Register with email verification
   - Manage allergies
   - Update profile information

2. **Prescription Management**
   - Upload prescription PDFs
   - Track prescription status
   - View prescription details and medications
   - Request prescription dispensal

3. **Repeat Management**
   - View remaining repeats
   - Request prescription repeats
   - Automatic validation of available repeats

4. **Order Management**
   - View order history
   - Track order status
   - Receive email notifications when ready

5. **Reporting**
   - Generate prescription history reports
   - Filter by date range
   - Group by patient, doctor, or medication

## API Endpoints

### Authentication
- `POST /api/auth/register-customer` - Register new customer
- `POST /api/auth/login` - Login with email/password
- `POST /api/auth/reset-password` - Request password reset
- `POST /api/auth/change-password` - Change password (requires auth)

### Pharmacy Manager (Protected - Manager role required)
- `GET/POST /api/pharmacy` - Manage pharmacy details
- `GET/POST/PUT/DELETE /api/activeingredients` - Manage active ingredients
- `GET/POST/PUT/DELETE /api/dosageforms` - Manage dosage forms
- `GET/POST/PUT/DELETE /api/suppliers` - Manage suppliers
- `GET/POST/PUT/DELETE /api/medications` - Manage medications
- `GET /api/medications/reorder-level` - Get low stock medications
- `GET/POST/PUT/DELETE /api/doctors` - Manage doctors
- `GET/POST/PUT/DELETE /api/pharmacists` - Manage pharmacists
- `POST /api/stock/update` - Update stock quantity
- `POST /api/stock/increment` - Increment stock
- `GET/POST /api/medicationorders` - Manage supplier orders
- `POST /api/medicationorders/{id}/receive` - Mark order as received

### Pharmacist (Protected - Pharmacist role required)
- `POST /api/prescriptions/load` - Load new prescription
- `POST /api/prescriptions/{id}/dispense` - Dispense medication
- `GET /api/prescriptions` - Get pending prescriptions
- `GET /api/prescriptions/{id}` - Get prescription details
- `GET /api/prescriptions/{id}/allergies` - Check patient allergies
- `GET /api/reports/dispensing` - Generate pharmacist report

### Customer (Protected - Customer role required)
- `POST /api/prescriptions/upload` - Upload prescription
- `GET /api/prescriptions` - Get customer prescriptions
- `GET /api/prescriptions/{id}` - Get prescription details
- `POST /api/orders` - Request prescription dispensal
- `POST /api/orders/repeat` - Request repeat
- `GET /api/orders` - Get customer orders
- `GET /api/orders/{id}` - Get order details
- `GET /api/repeats/{prescriptionId}` - Get remaining repeats
- `GET /api/reports/customer` - Generate customer report

## Test Data

The system includes comprehensive test data that can be seeded into the database. This includes:

- 1 Pharmacy with details
- 3 Active Ingredients (Paracetamol, Ibuprofen, Amoxicillin)
- 3 Dosage Forms (Tablet, Capsule, Syrup)
- 2 Medication Suppliers with contact information
- 10 Sample Medications with pricing and stock
- 5 Doctors
- 2 Pharmacists with different roles
- 3 Sample Customers with allergies
- Sample prescriptions and orders

### Seeding Test Data

```csharp
// In Program.cs, after migrations:
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
    DataSeeder.SeedTestData(context);
}
```

### Sample Credentials for Testing

**Pharmacy Manager:**
- Email: manager@ibhayipharmacy.com
- Password: Manager@123

**Pharmacist:**
- Email: pharmacist@ibhayipharmacy.com
- Password: (Auto-generated on first creation)

**Customer:**
- Email: customer@example.com
- Password: Customer@123

## Security Features

1. **Password Security**
   - PBKDF2-based hashing with SHA256
   - Random salt generation (16 bytes)
   - 10,000 iterations for PBKDF2

2. **Authentication**
   - JWT Bearer tokens with configurable expiration
   - Role-based authorization (Manager, Pharmacist, Customer)
   - Automatic token validation on protected endpoints

3. **Data Protection**
   - SQL injection protection via Entity Framework
   - CORS policy configuration
   - HTTPS enforcement in production

## Email Service Configuration

The system supports email notifications for:
- Password resets
- Prescription ready for collection
- Medication orders to suppliers

**Configuration in appsettings.json:**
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

## Database Migrations

Create a new migration:
```bash
cd src/IbhayiPharm.API
dotnet ef migrations add [MigrationName] --project ../IbhayiPharm.Data
```

Apply migrations:
```bash
dotnet ef database update
```

Remove last migration:
```bash
dotnet ef migrations remove
```

## Development Guidelines

### Adding a New Feature

1. Create entity model in `IbhayiPharm.Models/Entities/`
2. Add DbSet to `PharmacyDbContext`
3. Create migration
4. Implement service in `IbhayiPharm.Business/Services/`
5. Create controller in `IbhayiPharm.API/Controllers/`
6. Add API endpoints to documentation

### Code Style

- Follow C# naming conventions (PascalCase for classes/methods, camelCase for parameters)
- Use async/await for all database operations
- Add XML documentation to public methods
- Use dependency injection for all services

## Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure database user has appropriate permissions

### Migration Errors
- Delete migrations that failed
- Reset database: `dotnet ef database drop` then `dotnet ef database update`
- Check for circular dependencies in entity relationships

### Authentication Failures
- Verify JWT secret key is configured
- Check token expiration settings
- Ensure user role is correctly set

## Future Enhancements

1. **PDF Report Generation**
   - Implement iTextSharp for professional PDF reports
   - Add charts and graphs for analytics

2. **Email Service**
   - Implement full SMTP email sending
   - Add email templates

3. **Payment Integration**
   - PayPal/Stripe integration
   - Invoice generation and tracking

4. **Mobile App**
   - Flutter app for customers
   - Push notifications

5. **Analytics**
   - Dashboard with KPIs
   - Sales trends
   - Inventory forecasting

6. **Audit Trail**
   - Track all user actions
   - Compliance reporting

## Contributing

1. Create a new branch for your feature
2. Commit changes with clear messages
3. Submit a pull request with description

## License

This project is developed for ONP400 2025 SD course at Nelson Mandela University.

## Support

For issues or questions, contact the development team or create an issue in the repository.

## Changelog

### Version 1.0.0 (Initial Release)
- Core project structure and database schema
- Authentication and authorization system
- Pharmacy manager features
- Pharmacist features
- Customer features
- Basic API endpoints
- Swagger documentation

---

**Last Updated**: November 2025
**Project Status**: Active Development
ONP400
