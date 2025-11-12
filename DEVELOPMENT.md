# Development Guidelines for Ibhayi Pharmacy System

## Project Structure

```
src/
├── IbhayiPharm.Models/          # Data models layer
│   └── Entities/                # Database entity classes
│
├── IbhayiPharm.Data/            # Data access layer
│   ├── PharmacyDbContext.cs     # EF Core DbContext
│   └── Migrations/              # Database migrations (auto-generated)
│
├── IbhayiPharm.Business/        # Business logic layer
│   ├── Security/                # Authentication & hashing
│   │   ├── PasswordHasher.cs
│   │   └── TokenService.cs
│   └── Services/                # Business services
│       ├── AuthenticationService.cs
│       ├── PharmacyManagerService.cs
│       ├── PharmacistService.cs
│       ├── CustomerService.cs
│       └── EmailService.cs
│
└── IbhayiPharm.API/             # API presentation layer
    ├── Controllers/             # REST endpoints
    ├── Seeding/                 # Data seeding
    ├── Program.cs               # Application setup
    ├── appsettings.json         # Configuration
    └── Properties/
        └── launchSettings.json  # Launch configuration
```

## Adding New Features

### Step 1: Create Entity Model

Create a new file in `IbhayiPharm.Models/Entities/`:

```csharp
namespace IbhayiPharm.Models.Entities;

public class YourEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<RelatedEntity> RelatedEntities { get; set; } = new List<RelatedEntity>();
}
```

### Step 2: Add DbSet to DbContext

In `PharmacyDbContext.cs`:

```csharp
public DbSet<YourEntity> YourEntities { get; set; }
```

### Step 3: Configure Relationships

In `OnModelCreating()`:

```csharp
modelBuilder.Entity<YourEntity>()
    .HasMany(ye => ye.RelatedEntities)
    .WithOne(re => re.YourEntity)
    .HasForeignKey(re => re.YourEntityId)
    .OnDelete(DeleteBehavior.Cascade);
```

### Step 4: Create Migration

```bash
cd src/IbhayiPharm.API
dotnet ef migrations add AddYourEntity --project ../IbhayiPharm.Data
```

### Step 5: Create Service Interface

In `IbhayiPharm.Business/Services/`:

```csharp
public interface IYourEntityService
{
    Task<List<YourEntity>> GetAllAsync();
    Task<YourEntity?> GetByIdAsync(int id);
    Task<YourEntity> CreateAsync(YourEntity entity);
    Task<bool> UpdateAsync(YourEntity entity);
    Task<bool> DeleteAsync(int id);
}
```

### Step 6: Implement Service

```csharp
public class YourEntityService : IYourEntityService
{
    private readonly PharmacyDbContext _context;
    
    public YourEntityService(PharmacyDbContext context)
    {
        _context = context;
    }
    
    // Implement methods...
}
```

### Step 7: Register Service

In `Program.cs`:

```csharp
builder.Services.AddScoped<IYourEntityService, YourEntityService>();
```

### Step 8: Create Controller

In `IbhayiPharm.API/Controllers/`:

```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize] // Add if authentication required
public class YourEntityController : ControllerBase
{
    private readonly IYourEntityService _service;
    
    public YourEntityController(IYourEntityService service)
    {
        _service = service;
    }
    
    [HttpGet]
    [Authorize(Roles = "Manager")] // Role-based access
    public async Task<ActionResult<List<YourEntity>>> GetAll()
    {
        var entities = await _service.GetAllAsync();
        return Ok(entities);
    }
}
```

## Code Style Guidelines

### Naming Conventions

```csharp
// Classes and Methods - PascalCase
public class PatientService { }
public async Task<Patient> GetPatientAsync(int id) { }

// Properties - PascalCase
public string FirstName { get; set; }

// Private fields - camelCase with underscore prefix
private readonly ILogger _logger;

// Local variables - camelCase
var patientCount = patients.Count();

// Constants - UPPER_CASE
private const int MAX_LOGIN_ATTEMPTS = 5;
```

### Async/Await Pattern

Always use async for database operations:

```csharp
// ✓ Good
public async Task<Patient> GetPatientAsync(int id)
{
    return await _context.Patients.FindAsync(id);
}

// ✗ Bad
public Patient GetPatient(int id)
{
    return _context.Patients.Find(id);
}
```

### Error Handling

```csharp
try
{
    var patient = await _context.Patients.FindAsync(id);
    if (patient == null)
        return (false, "Patient not found", null);
    
    _context.Patients.Remove(patient);
    await _context.SaveChangesAsync();
    return (true, "Patient deleted successfully", null);
}
catch (Exception ex)
{
    _logger.LogError(ex, "Error deleting patient");
    return (false, $"Error: {ex.Message}", null);
}
```

### Dependency Injection

Use constructor injection, not field injection:

```csharp
// ✓ Good
public class MedicationService
{
    private readonly PharmacyDbContext _context;
    
    public MedicationService(PharmacyDbContext context)
    {
        _context = context;
    }
}

// ✗ Avoid
public class MedicationService
{
    [Inject]
    public PharmacyDbContext Context { get; set; }
}
```

## Testing

### Unit Testing (Future)

```bash
dotnet add package xunit
dotnet add package Moq
dotnet add package FluentAssertions
```

Example test:

```csharp
[Fact]
public async Task CreateMedication_WithValidData_ReturnsCreatedMedication()
{
    // Arrange
    var service = new MedicationService(_mockContext.Object);
    var medication = new Medication { Name = "Aspirin" };
    
    // Act
    var result = await service.CreateAsync(medication);
    
    // Assert
    result.Should().NotBeNull();
    result.Name.Should().Be("Aspirin");
}
```

## API Documentation

### Swagger Comments

Add XML documentation to controllers:

```csharp
/// <summary>
/// Gets a list of all medications
/// </summary>
/// <remarks>
/// This endpoint requires Manager or Pharmacist role.
/// </remarks>
/// <returns>List of medications with all details</returns>
/// <response code="200">Returns the medication list</response>
/// <response code="401">If user is not authenticated</response>
/// <response code="403">If user lacks required role</response>
[HttpGet]
[Authorize(Roles = "Manager,Pharmacist")]
[ProducesResponseType(typeof(List<MedicationDto>), StatusCodes.Status200OK)]
public async Task<ActionResult<List<Medication>>> GetAll()
{
    return Ok(await _service.GetAllAsync());
}
```

## Security Best Practices

### Input Validation

```csharp
// Always validate input
if (string.IsNullOrWhiteSpace(email))
    return BadRequest("Email is required");

if (!email.Contains("@"))
    return BadRequest("Invalid email format");
```

### SQL Injection Prevention

Always use parameterized queries (EF Core does this automatically):

```csharp
// ✓ Safe - EF Core parameterizes automatically
var patient = await _context.Patients
    .Where(p => p.Email == userInput)
    .FirstOrDefaultAsync();

// ✗ Never use string concatenation
var query = $"SELECT * FROM Patients WHERE Email = '{userInput}'"; // DANGEROUS!
```

### Authentication

Always check user role before sensitive operations:

```csharp
[Authorize(Roles = "Manager")]
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteMedication(int id)
{
    // Only Manager can delete medications
    var success = await _service.DeleteAsync(id);
    return success ? Ok() : NotFound();
}
```

## Performance Optimization

### Use Include for Related Data

```csharp
// ✓ Efficient - single query with joins
var prescriptions = await _context.Prescriptions
    .Include(p => p.Customer)
    .Include(p => p.Doctor)
    .Include(p => p.Medications)
    .ThenInclude(pm => pm.Medication)
    .ToListAsync();

// ✗ Inefficient - multiple queries
var prescriptions = await _context.Prescriptions.ToListAsync();
// This creates additional queries for each navigation property
```

### Pagination for Large Result Sets

```csharp
public async Task<List<Medication>> GetMedicationsAsync(int page = 1, int pageSize = 50)
{
    return await _context.Medications
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
}
```

### Use AsNoTracking for Read-Only Data

```csharp
// More efficient for read-only queries
var medications = await _context.Medications
    .AsNoTracking()
    .ToListAsync();
```

## Logging

Add logging to track important operations:

```csharp
public class MedicationService
{
    private readonly ILogger<MedicationService> _logger;
    
    public async Task<bool> UpdateAsync(Medication medication)
    {
        try
        {
            _context.Medications.Update(medication);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Medication {id} updated successfully", medication.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating medication {id}", medication.Id);
            return false;
        }
    }
}
```

## Git Workflow

### Branch Naming

```
feature/add-prescription-reports
bugfix/allergy-alert-not-showing
docs/update-setup-guide
refactor/optimize-database-queries
```

### Commit Messages

```
feat: Add prescription dispensing functionality
fix: Resolve incorrect allergy check logic
docs: Update API documentation
refactor: Simplify medication validation
chore: Update dependencies
```

### Pull Request Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Testing
Describe testing performed

## Checklist
- [ ] Code follows style guidelines
- [ ] Documentation is updated
- [ ] Database migrations tested
- [ ] No breaking changes introduced
```

## Useful Commands

```bash
# Restore packages
dotnet restore

# Build solution
dotnet build

# Run tests
dotnet test

# Create migration
dotnet ef migrations add [Name] --project ../IbhayiPharm.Data

# Update database
dotnet ef database update --project ../IbhayiPharm.Data

# View migration script
dotnet ef migrations script --project ../IbhayiPharm.Data

# Remove last migration
dotnet ef migrations remove --project ../IbhayiPharm.Data

# Run application
dotnet run

# Publish release build
dotnet publish -c Release

# Format code
dotnet format
```

## Resources

- [C# Coding Conventions](https://docs.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [ASP.NET Core Best Practices](https://docs.microsoft.com/aspnet/core/fundamentals/best-practices)
- [Entity Framework Core Documentation](https://docs.microsoft.com/ef/)
- [REST API Best Practices](https://restfulapi.net/)

---

**Last Updated**: November 2025
