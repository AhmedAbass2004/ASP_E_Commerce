using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts
{
    public interface IAuthenticationService
    {
        Task<Result<UserDTO>> LoginUserAsync(LoginDTO loginDTO, CancellationToken ct);
        Task<Result<UserDTO>> RegisterUserAsync(RegisterDTO registerDTO, CancellationToken ct);
    }
}
