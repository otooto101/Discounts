using Application.Interfaces;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Persistence.Identity;

namespace Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthService(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<UserRole?> LoginAsync(string email, string password, bool rememberMe)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null) return null;

            if (!user.IsActive)
            {
                throw new BusinessRuleException("Your account has been suspended. Please contact support.");
            }

            var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: true);

            if (!result.Succeeded) return null;

            var roles = await _userManager.GetRolesAsync(user);
            var primaryRole = roles.FirstOrDefault() ?? nameof(UserRole.Customer);

            if (Enum.TryParse<UserRole>(primaryRole, true, out var roleEnum))
            {
                return roleEnum;
            }

            return UserRole.Customer;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<string> RegisterUserAsync(string email, string password, UserRole role)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new DomainValidationException(result.Errors.First().Description);
            }

            await _userManager.AddToRoleAsync(user, role.ToString());

            return user.Id;
        }

        public async Task UpdatePasswordAsync(string identityId, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(identityId)
                ?? throw new BusinessRuleException("User not found.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
            {
                throw new BusinessRuleException(result.Errors.First().Description);
            }
        }

        public async Task<bool> ToggleUserStatusAsync(string identityId)
        {
            var user = await _userManager.FindByIdAsync(identityId)
                ?? throw new BusinessRuleException("User account not found.");

            user.IsActive = !user.IsActive;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new BusinessRuleException("Failed to update user status.");
            }

            return user.IsActive;
        }

        public async Task UpdateEmailAsync(string identityId, string newEmail)
        {
            var user = await _userManager.FindByIdAsync(identityId)
                ?? throw new BusinessRuleException("User not found.");

            if (!string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
            {
                // Prevent duplicate emails
                var existingUser = await _userManager.FindByEmailAsync(newEmail);
                if (existingUser != null && existingUser.Id != identityId)
                {
                    throw new BusinessRuleException("This email is already in use by another account.");
                }

                user.Email = newEmail;
                user.UserName = newEmail; // Keep UserName and Email identical

                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    throw new BusinessRuleException(result.Errors.First().Description);
                }
            }
        }
    }
}