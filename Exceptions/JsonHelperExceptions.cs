namespace Ryuji.App.Core.Exceptions;

/// <summary>
/// Base exception class for errors related to JSON helper operations.
/// </summary>
public class JsonHelperExceptions : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="JsonHelperExceptions"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public JsonHelperExceptions(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonHelperExceptions"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public JsonHelperExceptions(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when an unknown or unsupported element type is encountered during JSON helper operations.
/// </summary>
public class UnknownElementTypeException : JsonHelperExceptions
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnknownElementTypeException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the unknown or unsupported element type.</param>
    public UnknownElementTypeException(string message = "Unknown") : base($"Unknown or unsupported element type: {message}") { }
}

/// <summary>
/// Exception thrown when an element type does not match the expected type during JSON helper operations.
/// </summary>
public class UnmatchedElementTypeException : JsonHelperExceptions
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnmatchedElementTypeException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the unmatched element type.</param>
    public UnmatchedElementTypeException(string message = "Unmatched") : base($"Unmatched element type: {message}") { }
}