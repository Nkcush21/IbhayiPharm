namespace IbhayiPharm.Business.Services;

public interface IEmailService
{
    Task<bool> SendPasswordResetEmailAsync(string email, string temporaryPassword);
    Task<bool> SendPrescriptionReadyEmailAsync(string email, string customerName, int prescriptionId);
    Task<bool> SendMedicationOrderEmailAsync(string supplierEmail, string supplierName, List<MedicationOrderDetail> items, string orderNumber);
}

public class MedicationOrderDetail
{
    public string MedicationName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total => Quantity * UnitPrice;
}

public class EmailService : IEmailService
{
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUsername;
    private readonly string _smtpPassword;
    private readonly string _fromEmail;
    private readonly string _fromName;

    public EmailService(string smtpHost, int smtpPort, string smtpUsername, string smtpPassword, string fromEmail, string fromName)
    {
        _smtpHost = smtpHost;
        _smtpPort = smtpPort;
        _smtpUsername = smtpUsername;
        _smtpPassword = smtpPassword;
        _fromEmail = fromEmail;
        _fromName = fromName;
    }

    public Task<bool> SendPasswordResetEmailAsync(string email, string temporaryPassword)
    {
        // TODO: Implement SMTP email sending
        // For now, this is a placeholder
        Console.WriteLine($"Sending password reset email to {email} with temporary password: {temporaryPassword}");
        return Task.FromResult(true);
    }

    public Task<bool> SendPrescriptionReadyEmailAsync(string email, string customerName, int prescriptionId)
    {
        // TODO: Implement SMTP email sending
        Console.WriteLine($"Sending prescription ready notification to {email}");
        return Task.FromResult(true);
    }

    public Task<bool> SendMedicationOrderEmailAsync(string supplierEmail, string supplierName, List<MedicationOrderDetail> items, string orderNumber)
    {
        // TODO: Implement SMTP email sending
        Console.WriteLine($"Sending medication order to {supplierEmail} - Order: {orderNumber}");
        return Task.FromResult(true);
    }
}
