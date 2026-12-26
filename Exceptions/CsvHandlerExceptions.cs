namespace Ryuji.App.Core.Exceptions;

public class CsvHandlerExceptions : Exception
{
    public CsvHandlerExceptions(string message) : base(message) { }
    public CsvHandlerExceptions(string message, Exception inner_exception) : base(message, inner_exception) { }

    public class InvalidCSVException : CsvHandlerExceptions
    {
        public InvalidCSVException(string message = "") : base($"Invalid CSV format: {message}") { }
    }

    public class InvalidArgumentException : CsvHandlerExceptions
    {
        public InvalidArgumentException(string message = "") : base($"Invalid argument: {message}") { }
    }
}