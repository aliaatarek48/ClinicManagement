namespace ClinicManagement.Api.Exceptions;

// A broken business rule. It carries the message and the HTTP status for the client.
public class AppException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
