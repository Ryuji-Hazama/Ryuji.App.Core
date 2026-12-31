namespace Ryuji.App.Core.Exceptions;

/// <summary>
/// Base exception class for CSV handler related errors.
/// </summary>
public class CsvHandlerExceptions : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvHandlerExceptions"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public CsvHandlerExceptions(string message) : base(message) { }
    /// <summary>
    /// Initializes a new instance of the <see cref="CsvHandlerExceptions"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="inner_exception">The exception that is the cause of the current exception.</param>
    public CsvHandlerExceptions(string message, Exception inner_exception) : base(message, inner_exception) { }

    /// <summary>
    /// Exception thrown when the CSV format is invalid.
    /// </summary>
    public class InvalidCSVException : CsvHandlerExceptions
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidCSVException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public InvalidCSVException(string message = "") : base($"Invalid CSV format: {message}") { }
    }

    /// <summary>
    /// Exception thrown when an argument is invalid.
    /// </summary>
    public class InvalidArgumentException : CsvHandlerExceptions
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidArgumentException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public InvalidArgumentException(string message = "") : base($"Invalid argument: {message}") { }
    }
}