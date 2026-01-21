namespace SocietyMgmt.Shared.Exceptions;

/// <summary>
/// Base exception for application-specific exceptions
/// </summary>
public class AppException : Exception
{
    public int StatusCode { get; }

    public AppException(string message, int statusCode = 400) : base(message)
    {
        StatusCode = statusCode;
    }

    public AppException(string message, Exception innerException, int statusCode = 400)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}

/// <summary>
/// Exception thrown when a resource is not found
/// </summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message, 404)
    {
    }

    public NotFoundException(string entityName, Guid id)
        : base($"{entityName} with ID '{id}' was not found.", 404)
    {
    }
}

/// <summary>
/// Exception thrown for authentication failures
/// </summary>
public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Unauthorized access")
        : base(message, 401)
    {
    }
}

/// <summary>
/// Exception thrown for authorization failures
/// </summary>
public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Access forbidden")
        : base(message, 403)
    {
    }
}

/// <summary>
/// Exception thrown for validation failures
/// </summary>
public class ValidationException : AppException
{
    public Dictionary<string, string[]> Errors { get; }

    public ValidationException(string message) : base(message, 400)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(Dictionary<string, string[]> errors)
        : base("One or more validation errors occurred.", 400)
    {
        Errors = errors;
    }
}

/// <summary>
/// Exception thrown when a duplicate resource is found
/// </summary>
public class DuplicateException : AppException
{
    public DuplicateException(string message) : base(message, 409)
    {
    }

    public DuplicateException(string entityName, string field, string value)
        : base($"{entityName} with {field} '{value}' already exists.", 409)
    {
    }
}

/// <summary>
/// Exception thrown for business rule violations
/// </summary>
public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message, 422)
    {
    }
}
