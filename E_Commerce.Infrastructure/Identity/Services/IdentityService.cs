using E_Commerce.Application.Common;
using E_Commerce.Application.Common.Models;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure.Identity.Services
{
    internal class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityService(UserManager<ApplicationUser> userManager) =>
            _userManager = userManager;

        public async Task<Result<IdentityUserResult>> GetUserByEmailAsync(
            string email,
            CancellationToken ct = default
        )
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Error.NotFound("User.NotFound", $"User with email {email} not found.");

            return new IdentityUserResult(user.Id, user.Email!, user.DisplayName, user.UserName!);
        }

        public async Task<Result<bool>> CheckPasswordAsync(
            string email,
            string password,
            CancellationToken ct = default
        )
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Error.NotFound("User.NotFound", $"User with email {email} not found.");

            return await _userManager.CheckPasswordAsync(user, password);
        }

        public async Task<Result<IdentityUserResult>> CreateUserAsync(
            RegisterDTO registerDTO,
            CancellationToken ct = default
        )
        {
            var user = new ApplicationUser
            {
                Email = registerDTO.Email,
                UserName = registerDTO.UserName,
                DisplayName = registerDTO.DisplayName,
                PhoneNumber = registerDTO.PhoneNumber,
            };

            var result = await _userManager.CreateAsync(user, registerDTO.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => new Error(e.Code, e.Description)).ToList();
                return errors;
            }

            return new IdentityUserResult(user.Id, user.Email!, user.DisplayName, user.UserName!);
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(
            string email,
            CancellationToken ct = default
        )
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Error.NotFound("User.NotFound", $"User with email {email} not found.");

            var roles = await _userManager.GetRolesAsync(user);
            return roles.ToList();
        }
    }
}
