using E_Commerce.Application.Common;
using E_Commerce.Application.Common.Models;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts
{
    public interface IIdentityService
    {
        Task<Result<IdentityUserResult>> GetUserByEmailAsync(string email, CancellationToken ct);
        Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct);
        Task<Result<IdentityUserResult>> CreateUserAsync(
            RegisterDTO registerDTO,
            CancellationToken ct
        );
    }
}
