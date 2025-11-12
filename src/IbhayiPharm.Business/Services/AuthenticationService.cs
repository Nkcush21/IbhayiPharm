using IbhayiPharm.Data;
using IbhayiPharm.Models.Entities;

namespace IbhayiPharm.Business.Services;

public interface IAuthenticationService
{
    Task<(bool success, string message, User? user)> RegisterCustomerAsync(string firstName, string lastName, string email, string idNumber, string cellphone, string password, string? allergies);
    Task<(bool success, string message, string? token)> LoginAsync(string email, string password);
    Task<bool> ResetPasswordAsync(string email);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly PharmacyDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;

    public AuthenticationService(
        PharmacyDbContext context, 
        IPasswordHasher passwordHasher, 
        ITokenService tokenService,
        IEmailService emailService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _emailService = emailService;
    }

    public async Task<(bool success, string message, User? user)> RegisterCustomerAsync(
        string firstName, 
        string lastName, 
        string email, 
        string idNumber, 
        string cellphone, 
        string password,
        string? allergies)
    {
        // Check if user already exists
        if (_context.Users.Any(u => u.Email == email))
            return (false, "Email already registered", null);

        try
        {
            var customer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Username = email,
                IdNumber = idNumber,
                CellphoneNumber = cellphone,
                Allergies = allergies,
                PasswordHash = _passwordHasher.HashPassword(password),
                Role = UserRole.Customer,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return (true, "Registration successful", customer);
        }
        catch (Exception ex)
        {
            return (false, $"Registration failed: {ex.Message}", null);
        }
    }

    public async Task<(bool success, string message, string? token)> LoginAsync(string email, string password)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email && u.IsActive);
        
        if (user == null)
            return (false, "Invalid email or password", null);

        if (!_passwordHasher.VerifyPassword(password, user.PasswordHash))
            return (false, "Invalid email or password", null);

        try
        {
            // Check if pharmacist needs to change password on first login
            if (user is Pharmacist pharmacist && pharmacist.FirstTimeLogin)
                return (false, "FirstTimeLoginRequired", null);

            var token = _tokenService.GenerateToken(user);
            return (true, "Login successful", token);
        }
        catch (Exception ex)
        {
            return (false, $"Login failed: {ex.Message}", null);
        }
    }

    public async Task<bool> ResetPasswordAsync(string email)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        
        if (user == null)
            return false;

        try
        {
            var newPassword = GenerateTemporaryPassword();
            user.PasswordHash = _passwordHasher.HashPassword(newPassword);
            user.LastPasswordChangeDate = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            // Send email with new password
            await _emailService.SendPasswordResetEmailAsync(user.Email, newPassword);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = _context.Users.FirstOrDefault(u => u.Id == userId);
        
        if (user == null)
            return false;

        if (!_passwordHasher.VerifyPassword(currentPassword, user.PasswordHash))
            return false;

        try
        {
            user.PasswordHash = _passwordHasher.HashPassword(newPassword);
            user.LastPasswordChangeDate = DateTime.UtcNow;

            if (user is Pharmacist pharmacist)
                pharmacist.FirstTimeLogin = false;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return true;
        }
        catch
        {
            return false;
        }
    }

    private string GenerateTemporaryPassword()
    {
        const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%";
        var random = new Random();
        var password = new System.Text.StringBuilder();

        for (int i = 0; i < 12; i++)
            password.Append(validChars[random.Next(validChars.Length)]);

        return password.ToString();
    }
}
