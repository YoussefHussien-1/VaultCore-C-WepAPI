using VaultCore.Interfaces;
using MailKit.Net.Smtp;
using Spire.Email;
using MimeKit;
using Spire.Email.Smtp;

namespace VaultCore.Services
{
    public class NotificationServices : INotificationService
    {
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("VaultCore Support", "youssefrtsdfg@gmail.com"));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            // دعم الـ HTML بالكامل
            var bodyBuilder = new BodyBuilder { HtmlBody = body };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();
            await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync("youssefrtsdfg@gmail.com", "oomk jumk hlcj zgyo");
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public Task<string> GenerateOTPAsync()
        {
            var otp = new Random().Next(100000, 999999).ToString();
            return Task.FromResult(otp);
        }
    }
}