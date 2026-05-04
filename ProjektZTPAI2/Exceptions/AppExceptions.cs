namespace ProjektZTPAI2.Exceptions;

public class NotFoundException : Exception
{
    public string Code { get; }
    public NotFoundException(string code, string message) : base(message) => Code = code;
}

public class ForbiddenException : Exception
{
    public string Code { get; }
    public ForbiddenException(string code, string message) : base(message) => Code = code;
}

public class BadRequestException : Exception
{
    public string Code { get; }
    public BadRequestException(string code, string message) : base(message) => Code = code;
}

public class ConflictException : Exception
{
    public string Code { get; }
    public ConflictException(string code, string message) : base(message) => Code = code;
}

public class UnauthorizedException : Exception
{
    public string Code { get; }
    public UnauthorizedException(string code, string message) : base(message) => Code = code;
}

