using Application.Common.Dtos;
using Application.Interfaces.Repositories;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Identity;

namespace Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppIdentityDbContext _context;

        public UserRepository(UserManager<ApplicationUser> userManager, AppIdentityDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<UserStatisticsDto> GetUserStatisticsAsync(CancellationToken ct = default)
        {
            var stats = await _context.Users
                .Join(_context.UserRoles, u => u.Id, ur => ur.UserId, (u, ur) => new { u, ur })
                .Join(_context.Roles, x => x.ur.RoleId, r => r.Id, (x, r) => new { RoleName = r.Name })
                .GroupBy(x => x.RoleName)
                .Select(g => new { Role = g.Key, Count = g.Count() })
                .ToListAsync(ct);

            int merchants = stats.FirstOrDefault(s => s.Role == nameof(UserRole.Merchant))?.Count ?? 0;
            int customers = stats.FirstOrDefault(s => s.Role == nameof(UserRole.Customer))?.Count ?? 0;

            return new UserStatisticsDto
            {
                Total = merchants + customers,
                Merchants = merchants,
                Customers = customers
            };
        }

        public async Task<string> CreateUserAsync(CreateUserDetails details, CancellationToken ct = default)
        {
            var user = new ApplicationUser
            {
                UserName = details.Email,
                Email = details.Email,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, details.Password);
            if (!result.Succeeded)
            {
                var friendlyErrors = result.Errors
                    .Where(e => e.Code != "DuplicateUserName")
                    .Select(e => e.Code switch
                    {
                        "DuplicateEmail" => "This email address is already registered.",
                        "PasswordTooShort" => "Passwords must be at least 6 characters.",
                        "PasswordRequiresDigit" => "Please include at least one number.",
                        _ => "There was a problem with your registration details."
                    });

                throw new BusinessRuleException(friendlyErrors.First());
            }

            var roleResult = await _userManager.AddToRoleAsync(user, details.Role.ToString());

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException("Account created, but we couldn't assign your permissions. Please contact support.");
            }

            return user.Id;
        }

        public async Task<bool> ToggleUserStatusAsync(string userId, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            user.IsActive = !user.IsActive;

            // Use UserManager.UpdateAsync to ensure security stamps and concurrency are handled
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<IEnumerable<UserBriefDto>> GetUsersBriefAsync(IEnumerable<string> identityIds, CancellationToken ct = default)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => identityIds.Contains(u.Id))
                .Select(u => new UserBriefDto
                {
                    IdentityId = u.Id,
                    Email = u.Email ?? "N/A",
                    IsActive = u.IsActive
                })
                .ToListAsync(ct);
        }
    }
}
