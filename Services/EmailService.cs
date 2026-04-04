using System.Threading.Tasks;
using LawFirmAPI.Services.Interfaces;

namespace LawFirmAPI.Services
{
    public class EmailService : IEmailService
    {
        // For production, implement actual email sending (SendGrid, SMTP, etc.)
        public Task SendEmailVerificationAsync(string email, string token)
        {
            // TODO: Implement actual email sending
            // For now, just log
            Console.WriteLine($"Send verification email to {email} with token: {token}");
            return Task.CompletedTask;
        }

        public Task SendPasswordResetEmailAsync(string email, string token)
        {
            Console.WriteLine($"Send password reset email to {email} with token: {token}");
            return Task.CompletedTask;
        }

        public Task SendOtpEmailAsync(string email, string otp)
        {
            Console.WriteLine($"Send OTP {otp} to {email}");
            return Task.CompletedTask;
        }
    }
}