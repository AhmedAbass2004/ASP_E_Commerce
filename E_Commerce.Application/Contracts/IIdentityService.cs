using E_Commerce.Application.Common;
using E_Commerce.Application.Common.Models;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts
{
    public interface IIdentityService
    {
        Task<Result<IdentityUserResult>> GetUserByEmailAsync(
            string email,
            CancellationToken ct = default
        );
        Task<Result<bool>> CheckPasswordAsync(
            string email,
            string password,
            CancellationToken ct = default
        );
        Task<Result<IdentityUserResult>> CreateUserAsync(
            RegisterDTO registerDTO,
            CancellationToken ct = default
        );
        Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(
            string email,
            CancellationToken ct = default
        );
    }
}
