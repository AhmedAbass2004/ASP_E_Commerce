using E_Commerce.Application.Common;
using E_Commerce.Application.Common.Models;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Services
{
    internal class AuthenticationService(
        IIdentityService identityService,
        IIdentityTokenService tokenService
    ) : IAuthenticationService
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

            var tokenResult = await createTokenAsync(userResult.Data, ct);

            if (!tokenResult.Success)
                return tokenResult.Errors;

            return new UserDTO
            {
                Email = userResult.Data.Email,
                DisplayName = userResult.Data.DisplayName,
                Token = tokenResult.Data,
            };
        }

        public async Task<Result<UserDTO>> RegisterUserAsync(
            RegisterDTO registerDTO,
            CancellationToken ct
        )
        {
            var userResult = await identityService.CreateUserAsync(registerDTO, ct);

            if (!userResult.Success)
                return userResult.Errors;

            var tokenResult = await createTokenAsync(userResult.Data, ct);

            if (!tokenResult.Success)
                return tokenResult.Errors;

            return new UserDTO
            {
                Email = userResult.Data.Email,
                DisplayName = userResult.Data.DisplayName,
                Token = tokenResult.Data,
            };
        }

        private async Task<Result<string>> createTokenAsync(
            IdentityUserResult user,
            CancellationToken ct
        )
        {
            var rolesResult = await identityService.GetUserRolesAsync(user.Email, ct);
            if (!rolesResult.Success)
                return rolesResult.Errors;
            var roles = rolesResult.Data;

            var tokenResult = tokenService.CreateToken(user.Id, user.Email, user.UserName, roles);

            if (!tokenResult.Success)
                return Error.Failure("Identity.Failure", "Token ins't created");

            return tokenResult.Data;
        }
    }
}
