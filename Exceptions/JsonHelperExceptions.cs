namespace Ryuji.App.Core.Exceptions;

public class JsonHelperExceptions : Exception
{
    public JsonHelperExceptions(string message) : base(message) { }
    public JsonHelperExceptions(string message, Exception innerException) : base(message, innerException) { }
}

public class UnknownElementTypeException : JsonHelperExceptions
{
    public UnknownElementTypeException(string message = "Unknown") : base($"Unknown or unsupported element type: {message}") { }
}