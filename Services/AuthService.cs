using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using LawFirmAPI.Data;
using LawFirmAPI.DTOs;
using LawFirmAPI.Models;
using LawFirmAPI.Services.Interfaces;
using BCrypt.Net;

namespace LawFirmAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthService(
            ApplicationDbContext context,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
        }
    
        public async Task<TokenResponseDto> RegisterAsync(RegisterDto registerDto, string ipAddress)
        {
            // Check if user already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == registerDto.Email);

            if (existingUser != null)
            {
                throw new Exception("User with this email already exists.");
            }

            // Generate username from email if not provided
            string username = registerDto.Email.Split('@')[0];

            // Make sure username is unique
            int counter = 1;
            string originalUsername = username;
            while (await _context.Users.AnyAsync(u => u.Username == username))
            {
                username = $"{originalUsername}{counter}";
                counter++;
            }

            // Create new user with default values
            var user = new User
            {
                Username = username,
                Email = registerDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                FirstName = registerDto.FullName?.Split(' ').FirstOrDefault() ?? "",
                LastName = registerDto.FullName?.Contains(' ') == true
                    ? registerDto.FullName.Substring(registerDto.FullName.IndexOf(' ') + 1)
                    : "",
                PhoneNumber = registerDto.PhoneNumber ?? "",
                IsEmailVerified = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                ProfileImageUrl = null,
                RegistrationStep = 1 // Just registered with email/password
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Assign default role
            var defaultRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "User");
            if (defaultRole != null)
            {
                _context.UserRoles.Add(new UserRole
                {
                    UserId = user.Id,
                    RoleId = defaultRole.Id,
                    AssignedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            // Create email verification token
            var verificationToken = GenerateRandomToken();
            var emailVerification = new EmailVerification
            {
                UserId = user.Id,
                Token = verificationToken,
                ExpiresAt = DateTime.UtcNow.AddHours(24),
                CreatedAt = DateTime.UtcNow
            };
            _context.EmailVerifications.Add(emailVerification);
            await _context.SaveChangesAsync();

            // Send verification email
            await _emailService.SendEmailVerificationAsync(user.Email, verificationToken);

            // Generate tokens
            return await GenerateTokensAsync(user, ipAddress);
        }

        public async Task<TokenResponseDto> LoginAsync(LoginDto loginDto, string ipAddress)
        {
            // Find user by email or username
            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Include(u => u.UserFirms)
                    .ThenInclude(uf => uf.Firm)
                .FirstOrDefaultAsync(u => u.Email == loginDto.UsernameOrEmail ||
                                         u.Username == loginDto.UsernameOrEmail);

            if (user == null)
            {
                throw new Exception("Invalid username/email or password.");
            }

            // Check if user is locked out
            if (user.IsLocked && user.LockoutEndDate > DateTime.UtcNow)
            {
                throw new Exception("Account is locked. Please try again later.");
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                // Increment failed access count
                user.AccessFailedCount++;

                // Lock account if too many failed attempts
                if (user.AccessFailedCount >= 5)
                {
                    user.IsLocked = true;
                    user.LockoutEndDate = DateTime.UtcNow.AddMinutes(15);
                }

                await _context.SaveChangesAsync();
                throw new Exception("Invalid username/email or password.");
            }

            // Reset failed access count
            user.AccessFailedCount = 0;
            user.LastLoginAt = DateTime.UtcNow;
            user.LastLoginIp = ipAddress;
            await _context.SaveChangesAsync();

            // Get primary firm
            var primaryFirm = user.UserFirms?.FirstOrDefault(uf => uf.IsPrimary);

            // Log activity if user has a firm
            if (primaryFirm != null)
            {
                await LogActivityAsync(user.Id, primaryFirm.FirmId, "LOGIN", "User", user.Id, "User logged in");
            }

            // Generate tokens
            return await GenerateTokensAsync(user, ipAddress);
        }

        public async Task<UserDto> CompleteProfileAsync(long userId, CompleteProfileDto profileDto)
        {
            var user = await _context.Users
                .Include(u => u.UserFirms)
                    .ThenInclude(uf => uf.Firm)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new Exception("User not found.");
            }

            // Split full name into first and last name
            var nameParts = profileDto.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            user.FirstName = nameParts.FirstOrDefault() ?? "";
            user.LastName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "";

            // Store additional profile info
            user.Country = profileDto.Country;
            user.DateOfBirth = profileDto.DateOfBirth;
            user.Profession = profileDto.Profession;

            // Update registration step
            user.RegistrationStep = 2; // Profile completed

            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return MapToUserDto(user);
        }

        public async Task<UserDto> AddFirmDetailsAsync(long userId, FirmDetailsDto firmDto)
        {
            var user = await _context.Users
                .Include(u => u.UserFirms)
                    .ThenInclude(uf => uf.Firm)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new Exception("User not found.");
            }

            // Create firm with ALL required properties
            var firm = new Firm
            {
                Name = firmDto.FirmName,
                LegalName = firmDto.LegalName ?? firmDto.FirmName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                RegistrationNumber = firmDto.RegistrationNumber ?? "",
                TaxNumber = firmDto.TaxNumber ?? "",
                Website = firmDto.Website ?? "",
                AddressLine1 = firmDto.AddressLine1 ?? "",
                AddressLine2 = firmDto.AddressLine2 ?? "",
                City = firmDto.City ?? "",
                State = firmDto.State ?? "",
                PostalCode = firmDto.PostalCode ?? "",
                Country = firmDto.Country ?? user.Country ?? "",
                LogoUrl = "", // Empty string instead of null
                CreatedAt = DateTime.UtcNow
            };

            _context.Firms.Add(firm);
            await _context.SaveChangesAsync();

            // Create default firm settings with ALL required properties
            var firmSettings = new FirmSettings
            {
                FirmId = firm.Id,
                Timezone = "UTC",
                DateFormat = "YYYY-MM-DD",
                TimeFormat = "24H",
                Currency = "USD",
                BusinessHours = "{}", // Default empty JSON object
                EmailSignature = "",
                CreatedAt = DateTime.UtcNow
            };

            _context.FirmSettings.Add(firmSettings);
            await _context.SaveChangesAsync();

            // Assign user to firm
            _context.UserFirms.Add(new UserFirm
            {
                UserId = user.Id,
                FirmId = firm.Id,
                IsPrimary = true,
                JoinedAt = DateTime.UtcNow
            });

            // Update user registration step
            user.RegistrationStep = 3;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedUser = await _context.Users
                .Include(u => u.UserFirms)
                    .ThenInclude(uf => uf.Firm)
                .FirstOrDefaultAsync(u => u.Id == userId);

            return MapToUserDto(updatedUser);
        }


        public async Task<TokenResponseDto> RefreshTokenAsync(string refreshToken, string ipAddress)
        {
            var refreshTokenEntity = await _context.RefreshTokens
                .Include(rt => rt.User)
                    .ThenInclude(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                .Include(rt => rt.User)
                    .ThenInclude(u => u.UserFirms)
                        .ThenInclude(uf => uf.Firm)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (refreshTokenEntity == null)
            {
                throw new Exception("Invalid refresh token.");
            }

            if (refreshTokenEntity.Revoked)
            {
                throw new Exception("Refresh token has been revoked.");
            }

            if (refreshTokenEntity.ExpiresAt < DateTime.UtcNow)
            {
                throw new Exception("Refresh token has expired.");
            }

            var user = refreshTokenEntity.User;

            // Revoke current refresh token
            refreshTokenEntity.Revoked = true;
            refreshTokenEntity.ReplacedByToken = GenerateRefreshToken();

            // Generate new tokens
            return await GenerateTokensAsync(user, ipAddress);
        }

        public async Task<bool> RevokeTokenAsync(string refreshToken, string ipAddress)
        {
            var refreshTokenEntity = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (refreshTokenEntity == null)
            {
                return false;
            }

            refreshTokenEntity.Revoked = true;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ChangePasswordAsync(long userId, ChangePasswordDto changePasswordDto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            // Verify current password
            if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
            {
                throw new Exception("Current password is incorrect.");
            }

            // Update password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == forgotPasswordDto.Email);

            if (user == null)
            {
                // Don't reveal that user doesn't exist
                return true;
            }

            // Generate password reset token
            var resetToken = GenerateRandomToken();
            var passwordReset = new PasswordReset
            {
                UserId = user.Id,
                Token = resetToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                CreatedAt = DateTime.UtcNow
            };

            _context.PasswordResets.Add(passwordReset);
            await _context.SaveChangesAsync();

            // Send password reset email
            await _emailService.SendPasswordResetEmailAsync(user.Email, resetToken);

            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            var passwordReset = await _context.PasswordResets
                .Include(pr => pr.User)
                .FirstOrDefaultAsync(pr => pr.Token == resetPasswordDto.Token &&
                                          pr.User.Email == resetPasswordDto.Email);

            if (passwordReset == null)
            {
                throw new Exception("Invalid password reset token.");
            }

            if (passwordReset.UsedAt.HasValue)
            {
                throw new Exception("Password reset token has already been used.");
            }

            if (passwordReset.ExpiresAt < DateTime.UtcNow)
            {
                throw new Exception("Password reset token has expired.");
            }

            // Update password
            passwordReset.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(resetPasswordDto.NewPassword);
            passwordReset.UsedAt = DateTime.UtcNow;
            passwordReset.User.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> VerifyEmailAsync(VerifyEmailDto verifyEmailDto)
        {
            var emailVerification = await _context.EmailVerifications
                .Include(ev => ev.User)
                .FirstOrDefaultAsync(ev => ev.Token == verifyEmailDto.Token &&
                                          ev.User.Email == verifyEmailDto.Email);

            if (emailVerification == null)
            {
                throw new Exception("Invalid email verification token.");
            }

            if (emailVerification.VerifiedAt.HasValue)
            {
                throw new Exception("Email has already been verified.");
            }

            if (emailVerification.ExpiresAt < DateTime.UtcNow)
            {
                throw new Exception("Email verification token has expired.");
            }

            emailVerification.VerifiedAt = DateTime.UtcNow;
            emailVerification.User.IsEmailVerified = true;
            emailVerification.User.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<UserDto> GetUserProfileAsync(long userId)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(u => u.UserFirms)
                    .ThenInclude(uf => uf.Firm)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new Exception("User not found.");
            }

            return MapToUserDto(user);
        }

        public async Task<UserDto> UpdateUserProfileAsync(long userId, UpdateUserProfileDto updateProfileDto)
        {
            var user = await _context.Users
                .Include(u => u.UserFirms)
                    .ThenInclude(uf => uf.Firm)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new Exception("User not found.");
            }

            if (!string.IsNullOrEmpty(updateProfileDto.FirstName))
                user.FirstName = updateProfileDto.FirstName;

            if (!string.IsNullOrEmpty(updateProfileDto.LastName))
                user.LastName = updateProfileDto.LastName;

            if (!string.IsNullOrEmpty(updateProfileDto.PhoneNumber))
                user.PhoneNumber = updateProfileDto.PhoneNumber;

            if (!string.IsNullOrEmpty(updateProfileDto.ProfileImageUrl))
                user.ProfileImageUrl = updateProfileDto.ProfileImageUrl;

            if (!string.IsNullOrEmpty(updateProfileDto.Country))
                user.Country = updateProfileDto.Country;

            if (updateProfileDto.DateOfBirth.HasValue)
                user.DateOfBirth = updateProfileDto.DateOfBirth;

            if (!string.IsNullOrEmpty(updateProfileDto.Profession))
                user.Profession = updateProfileDto.Profession;

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToUserDto(user);
        }

        public async Task<bool> SendOtpAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return false;
            }

            // Generate 6-digit OTP
            var otp = new Random().Next(100000, 999999).ToString();

            var otpCode = new OtpCode
            {
                UserId = user.Id,
                Code = otp,
                Type = "LOGIN",
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                CreatedAt = DateTime.UtcNow
            };

            _context.OtpCodes.Add(otpCode);
            await _context.SaveChangesAsync();

            // Send OTP via email
            await _emailService.SendOtpEmailAsync(user.Email, otp);

            return true;
        }

        public async Task<bool> VerifyOtpAsync(OtpDto otpDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == otpDto.Email);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            var otpCode = await _context.OtpCodes
                .Where(o => o.UserId == user.Id && o.Code == otpDto.Code && o.Type == "LOGIN")
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (otpCode == null)
            {
                throw new Exception("Invalid OTP code.");
            }

            if (otpCode.UsedAt.HasValue)
            {
                throw new Exception("OTP code has already been used.");
            }

            if (otpCode.ExpiresAt < DateTime.UtcNow)
            {
                throw new Exception("OTP code has expired.");
            }

            otpCode.UsedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        // Private helper methods
        private async Task<TokenResponseDto> GenerateTokensAsync(User user, string ipAddress)
        {
            var accessToken = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken();

            // Save refresh token
            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedByIp = ipAddress,
                CreatedAt = DateTime.UtcNow,
                ReplacedByToken = null // Explicitly set to null
            };

            _context.RefreshTokens.Add(refreshTokenEntity);
            await _context.SaveChangesAsync();

            return new TokenResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                User = MapToUserDto(user)
            };
        }

        private string GenerateAccessToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("FirstName", user.FirstName ?? ""),
                new Claim("LastName", user.LastName ?? ""),
                new Claim("RegistrationStep", user.RegistrationStep.ToString())
            };

            // Add roles
            if (user.UserRoles != null)
            {
                foreach (var userRole in user.UserRoles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
                }
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddHours(1);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private string GenerateRandomToken()
        {
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        }

        private UserDto MapToUserDto(User user)
        {
            var roles = user.UserRoles?.Select(ur => ur.Role.Name).ToList() ?? new List<string>();

            // Get permissions from roles
            var permissions = user.UserRoles?
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => $"{rp.Permission.Resource}.{rp.Permission.Action}")
                .Distinct()
                .ToList() ?? new List<string>();

            // Get user's primary firm
            var primaryFirm = user.UserFirms?.FirstOrDefault(uf => uf.IsPrimary)?.Firm;

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                ProfileImageUrl = user.ProfileImageUrl,
                IsEmailVerified = user.IsEmailVerified,
                Roles = roles,
                Permissions = permissions,

                // New fields
                Country = user.Country,
                DateOfBirth = user.DateOfBirth,
                Profession = user.Profession,
                RegistrationStep = user.RegistrationStep,

                // Firm details (from the Firm model)
                FirmName = primaryFirm?.Name,
                FirmId = primaryFirm?.Id,
                FirmEmail = primaryFirm?.Email,
                FirmPhone = primaryFirm?.Phone,
                FirmAddress = $"{primaryFirm?.AddressLine1} {primaryFirm?.AddressLine2}".Trim(),
                FirmCity = primaryFirm?.City,
                FirmState = primaryFirm?.State,
                FirmCountry = primaryFirm?.Country,
                FirmPostalCode = primaryFirm?.PostalCode,
                FirmLogoUrl = primaryFirm?.LogoUrl,
                FirmWebsite = primaryFirm?.Website
            };
        }

        private async System.Threading.Tasks.Task LogActivityAsync(long userId, long firmId, string activityType, string entityType, long entityId, string description)
        {
            try
            {
                // Get entity name based on entity type
                string entityName = "";

                if (entityType == "User")
                {
                    var user = await _context.Users.FindAsync(entityId);
                    entityName = user?.Username ?? $"User {entityId}";
                }
                else if (entityType == "Firm")
                {
                    var firm = await _context.Firms.FindAsync(entityId);
                    entityName = firm?.Name ?? $"Firm {entityId}";
                }
                else
                {
                    entityName = $"{entityType} {entityId}";
                }

                var activity = new RecentActivity
                {
                    FirmId = firmId,
                    UserId = userId,
                    ActivityType = activityType,
                    EntityType = entityType,
                    EntityId = entityId,
                    EntityName = entityName,
                    Description = description,
                    // Metadata removed
                    CreatedAt = DateTime.UtcNow
                };

                _context.RecentActivities.Add(activity);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log error but don't throw - activity logging should not break the main flow
                Console.WriteLine($"Failed to log activity: {ex.Message}");
            }
        }
    }
}