namespace ClinicManagement.Api.Exceptions;

// 400: the request refers to something invalid (e.g. a clinic that doesn't exist).
public class BadRequestException(string message)
    : AppException(message, StatusCodes.Status400BadRequest);
