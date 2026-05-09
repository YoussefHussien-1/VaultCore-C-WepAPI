namespace VaultCore.Interfaces
{
    public interface INotificationService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task<string> GenerateOTPAsync(); 
    }
}