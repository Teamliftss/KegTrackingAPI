namespace KegTrackingAPI.Common.Exceptions
{
    /// <summary>400 - Bad input from client (validation failures, missing fields)</summary>
    public class BadRequestException : Exception
    {
        public IEnumerable<string> Errors { get; }
        public BadRequestException(string message) : base(message) => Errors = [message];
        public BadRequestException(IEnumerable<string> errors) : base("Validation failed") => Errors = errors;
    }

    /// <summary>401 - Unauthenticated (wrong password, expired token)</summary>
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message) { }
    }

    /// <summary>404 - Resource not found (user doesn't exist, keg missing, etc.)</summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string resource, object id)
            : base($"{resource} with id '{id}' was not found.") { }

        public NotFoundException(string message) : base(message) { }
    }

    /// <summary>409 - Conflict (duplicate email, username already taken)</summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }

    /// <summary>403 - Forbidden (authenticated but not authorized)</summary>
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message = "Access denied.") : base(message) { }
    }
}
