using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    // Registration DTO - Updated to match UI
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        // Optional fields that come later in the flow
        public string? FullName { get; set; }

        public string? Country { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? Profession { get; set; }

        // Firm details (from step 5)
        public string? FirmName { get; set; }

        public int? NumberOfPartners { get; set; }

        public int? NumberOfAssociates { get; set; }

        public int? NumberOfUsers { get; set; }

        public string? PracticeType { get; set; }
    }

    // Step 2: Complete Profile DTO
    public class CompleteProfileDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Profession { get; set; }
    }

    // Step 5: Firm Details DTO
    public class FirmDetailsDto
    {
        [Required]
        public string FirmName { get; set; }

        public string? LegalName { get; set; }

        public string? RegistrationNumber { get; set; }

        public string? TaxNumber { get; set; }

        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? PostalCode { get; set; }

        public string? Country { get; set; }

        public string? Website { get; set; }

        public int NumberOfPartners { get; set; }

        public int NumberOfAssociates { get; set; }

        public int NumberOfUsers { get; set; }

        public string PracticeType { get; set; }
    }


    // Login DTO
    public class LoginDto
    {
        [Required]
        public string UsernameOrEmail { get; set; }

        [Required]
        public string Password { get; set; }
    }

    // Token Response DTO
    public class TokenResponseDto
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
        public UserDto User { get; set; }
    }

    // User DTO
    public class UserDto
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string PhoneNumber { get; set; }
        public string? ProfileImageUrl { get; set; }
        public bool IsEmailVerified { get; set; }
        public List<string> Roles { get; set; }
        public List<string> Permissions { get; set; }


        // Additional fields from UI
        public string? Country { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Profession { get; set; }

        public int RegistrationStep { get; set; }

        public long? FirmId { get; set; }
        public string? FirmName { get; set; }
        public string? FirmLegalName { get; set; }
        public string? FirmEmail { get; set; }
        public string? FirmPhone { get; set; }
        public string? FirmWebsite { get; set; }
        public string? FirmAddress { get; set; }
        public string? FirmCity { get; set; }
        public string? FirmState { get; set; }
        public string? FirmCountry { get; set; }
        public string? FirmPostalCode { get; set; }
        public string? FirmLogoUrl { get; set; }
        public string? FirmRegistrationNumber { get; set; }
        public string? FirmTaxNumber { get; set; }
    }

    // Change Password DTO
    public class ChangePasswordDto
    {
        [Required]
        public string CurrentPassword { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string NewPassword { get; set; }

        [Required]
        [Compare("NewPassword")]
        public string ConfirmNewPassword { get; set; }
    }

    // Forgot Password DTO
    public class ForgotPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }

    // Reset Password DTO
    public class ResetPasswordDto
    {
        [Required]
        public string Token { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string NewPassword { get; set; }

        [Required]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; }
    }

    // Refresh Token DTO
    public class RefreshTokenDto
    {
        [Required]
        public string RefreshToken { get; set; }
    }

    // Verify Email DTO
    public class VerifyEmailDto
    {
        [Required]
        public string Token { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }

    // OTP DTO
    public class OtpDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string Code { get; set; }
    }

    // OTP Request DTO
    public class OtpRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }

    // Update User Profile DTO
    public class UpdateUserProfileDto
    {
        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? ProfileImageUrl { get; set; }

        public string? Country { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string? Profession { get; set; }
    }
}