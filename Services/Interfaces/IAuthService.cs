using System.Threading.Tasks;
using LawFirmAPI.DTOs;

namespace LawFirmAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDto> RegisterAsync(RegisterDto registerDto, string ipAddress);
        Task<TokenResponseDto> LoginAsync(LoginDto loginDto, string ipAddress);
        Task<TokenResponseDto> RefreshTokenAsync(string refreshToken, string ipAddress);
        Task<bool> RevokeTokenAsync(string refreshToken, string ipAddress);
        Task<bool> ChangePasswordAsync(long userId, ChangePasswordDto changePasswordDto);
        Task<bool> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
        Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
        Task<bool> VerifyEmailAsync(VerifyEmailDto verifyEmailDto);
        Task<UserDto> GetUserProfileAsync(long userId);
        Task<UserDto> UpdateUserProfileAsync(long userId, UpdateUserProfileDto updateProfileDto);
        Task<bool> SendOtpAsync(string email);
        Task<bool> VerifyOtpAsync(OtpDto otpDto);
        
        // New methods for multi-step registration
        Task<UserDto> CompleteProfileAsync(long userId, CompleteProfileDto profileDto);
        Task<UserDto> AddFirmDetailsAsync(long userId, FirmDetailsDto firmDto);
    }
}