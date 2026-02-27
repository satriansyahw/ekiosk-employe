namespace EKiosk.Application.Common.Exceptions;

public abstract class BaseException : Exception
{
    protected BaseException(string message) : base(message) { }
}

public class NotFoundException : BaseException
{
    public NotFoundException(string name, object key) 
        : base($"Entity \"{name}\" ({key}) was not found.") { }
}

public class ValidationException : BaseException
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException() 
        : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IDictionary<string, string[]> errors) : this()
    {
        Errors = errors;
    }
}

public class UnauthorizedException : BaseException
{
    public UnauthorizedException(string message) : base(message) { }
}

public class ForbiddenAccessException : BaseException
{
    public ForbiddenAccessException() : base("You do not have permission to access this resource.") { }
}
