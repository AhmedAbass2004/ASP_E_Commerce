using E_Commerce.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class APIBaseController : ControllerBase
    {
        protected ActionResult<TValue> ToActionResult<TValue>(Result<TValue> result) =>
            result.Success ? Ok(result.Data) : ToProblem(result);

        private ActionResult ToProblem(Result result)
        {
            var error = result.Errors[0];

            var statusCode = error.type switch
            {
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.InvalidCredentials => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError,
            };

            var problem = new ProblemDetails()
            {
                Status = statusCode,
                Title = error.Code,
                Detail = error.Message,
                Extensions = new Dictionary<string, object?> { ["errors"] = result.Errors },
            };

            return new ObjectResult(problem) { StatusCode = statusCode };
        }
    }
}
