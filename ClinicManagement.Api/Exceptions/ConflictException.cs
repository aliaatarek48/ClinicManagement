namespace ClinicManagement.Api.Exceptions;

// 409: the request conflicts with the current data (e.g. a duplicate email).
public class ConflictException(string message)
    : AppException(message, StatusCodes.Status409Conflict);
