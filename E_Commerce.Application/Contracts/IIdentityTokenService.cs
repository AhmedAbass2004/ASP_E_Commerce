using E_Commerce.Application.Common;

namespace E_Commerce.Application.Contracts
{
    public interface IIdentityTokenService
    {
        Result<string> CreateToken(
            string userId,
            string email,
            string userName,
            IEnumerable<string> roles
        );
    }
}
