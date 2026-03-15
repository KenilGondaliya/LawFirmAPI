using LawFirmAPI.Services.Interfaces;

namespace LawFirmAPI.Services
{
    public class EmailService : IEmailService
    {
        public Task SendEmailVerificationAsync(string email, string token)
        {
            return Task.CompletedTask;
        }

        public Task SendPasswordResetEmailAsync(string email, string token)
        {
            return Task.CompletedTask;
        }

        public Task SendOtpEmailAsync(string email, string otp)
        {
            return Task.CompletedTask;
        }
    }
}