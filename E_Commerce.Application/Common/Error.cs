using System.Text.Json.Serialization;

namespace E_Commerce.Application.Common
{
    public record Error(string Code, string Message, ErrorType type = ErrorType.Failure)
    {
        public static Error Failure(
            string code = "General.Failure",
            string message = "An error occurred."
        ) => new(code, message, ErrorType.Failure);

        public static Error Validation(
            string code = "General.Validation",
            string message = "A validation error occurred."
        ) => new(code, message, ErrorType.Validation);

        public static Error InvalidCredentials(
            string code = "General.InvalidCredentials",
            string message = "The provided credentials are invalid."
        ) => new(code, message, ErrorType.InvalidCredentials);

        public static Error Conflict(
            string code = "General.Conflict",
            string message = "A conflict occurred."
        ) => new(code, message, ErrorType.Conflict);

        public static Error NotFound(
            string code = "General.NotFound",
            string message = "The requested resource was not found."
        ) => new(code, message, ErrorType.NotFound);

        public static Error Unauthorized(
            string code = "General.Unauthorized",
            string message = "You are not authorized to perform this action."
        ) => new(code, message, ErrorType.Unauthorized);

        public static Error Forbidden(
            string code = "General.Forbidden",
            string message = "You do not have permission to perform this action."
        ) => new(code, message, ErrorType.Forbidden);
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    {
        Failure,
        Validation,
        Conflict,
        InvalidCredentials,
        NotFound,
        Unauthorized,
        Forbidden,
    }
}
