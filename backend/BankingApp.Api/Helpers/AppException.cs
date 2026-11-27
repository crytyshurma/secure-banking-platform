namespace BankingApp.Api.Helpers;

// Thrown by services when a request can't be completed (e.g. "Email already registered").
// ErrorHandlingMiddleware turns it into a JSON error response with the given status code.
public class AppException : Exception
{
    public int StatusCode { get; }

    public AppException(string message, int statusCode = StatusCodes.Status400BadRequest)
        : base(message)
    {
        StatusCode = statusCode;
    }
}
