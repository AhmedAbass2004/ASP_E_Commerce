using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class AuthenticationController : APIBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService) =>
            _authenticationService = authenticationService;

        [HttpPost("login")]
        public async Task<ActionResult<UserDTO>> LoginAsync(
            LoginDTO loginDTO,
            CancellationToken ct
        ) => ToActionResult(await _authenticationService.LoginUserAsync(loginDTO, ct));

        [HttpPost("register")]
        public async Task<ActionResult<UserDTO>> RegisterAsync(
            RegisterDTO registerDTO,
            CancellationToken ct
        ) => ToActionResult(await _authenticationService.RegisterUserAsync(registerDTO, ct));
    }
}
