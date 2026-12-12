namespace KalaaBook.Application.Common.Exceptions;

public abstract class AppException(string message, int statusCode, string title) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}

public sealed class NotFoundException(string message)
    : AppException(message, 404, "Resource Not Found");

public sealed class ConflictException(string message)
    : AppException(message, 409, "Conflict");

public sealed class ForbiddenException(string message)
    : AppException(message, 403, "Forbidden");

public sealed class UnauthorizedException(string message)
    : AppException(message, 401, "Unauthorized");

public sealed class BusinessRuleException(string message)
    : AppException(message, 422, "Business Rule Violation");
