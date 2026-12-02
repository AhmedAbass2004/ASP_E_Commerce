using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Services
{
    internal class AuthenticationService(IIdentityService identityService) : IAuthenticationService
    {
        public async Task<Result<UserDTO>> LoginUserAsync(LoginDTO loginDTO, CancellationToken ct)
        {
            var userResult = await identityService.GetUserByEmailAsync(loginDTO.Email, ct);
            if (!userResult.Success)
                return userResult.Errors;

            var passwordResult = await identityService.CheckPasswordAsync(
                loginDTO.Email,
                loginDTO.Password,
                ct
            );

            if (!passwordResult.Success)
                return passwordResult.Errors;
            if (!passwordResult.Data)
                return Error.Unauthorized("User.Unauthorized", "Invalid Email or Password.");

            return new UserDTO
            {
                Email = userResult.Data.Email,
                DisplayName = userResult.Data.DisplayName,
                Token = "Token",
            };
        }

        public async Task<Result<UserDTO>> RegisterUserAsync(
            RegisterDTO registerDTO,
            CancellationToken ct
        )
        {
            var userResult = await identityService.CreateUserAsync(registerDTO, ct);
            return userResult.Success
                ? new UserDTO
                {
                    Email = userResult.Data.Email,
                    DisplayName = userResult.Data.DisplayName,
                    Token = "Token",
                }
                : userResult.Errors;
        }
    }
}
