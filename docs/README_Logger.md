# Logger

&nbsp;&nbsp;&nbsp;&nbsp;The logger provides simple logging capabilities for the application core. It supports different log levels and can be easily integrated with external components.

- [Logger](#logger)
  - [Log Levels](#log-levels)
  - [Logger Usage](#logger-usage)
    - [Logger Initialization](#logger-initialization)
    - [Log a Message](#log-a-message)
    - [Log with an Exception](#log-with-an-exception)
  - [Logger Configuration](#logger-configuration)
    - [Programmatic Configuration](#programmatic-configuration)
    - [File-based Configuration](#file-based-configuration)

## Log Levels

- **Trace**: Detailed information, typically of interest only when diagnosing problems.
- **Debug**: Information useful for debugging the application.
- **Info**: General operational information about the application.
- **Warn**: Indications that something unexpected happened, or indicative of some problem in the near future.
- **Error**: Error events that might still allow the application to continue running.
- **Fatal**: Very severe error events that will presumably lead the application to abort.

## Logger Usage

&nbsp;&nbsp;&nbsp;&nbsp;To use the logger, you need to import LoggerFactory namespace first:

```csharp
using Ryuji.App.Core.LoggerFactory;
using System.Reflection;    // Optional, for getting the current method's declaring type
```

&nbsp;&nbsp;&nbsp;&nbsp;then

```csharp
ILogger logger = Logger.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType?.ToString() ?? typeof(Program).ToString());

logger.Info("Logger initialized successfully.");
```

- Use `GetLogger()` method instead of directly instantiating the `Logger` class for better management and consistency.

### Logger Initialization

&nbsp;&nbsp;&nbsp;&nbsp;You can initialize the logger in your class constructor or at the point where you need to log messages.

```csharp
ILogger GetLogger(
    string source
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|`source`|`string`|N/A|The source or context for the logger, typically the class or method name where the logger is used.|

### Log a Message

&nbsp;&nbsp;&nbsp;&nbsp;Once you have initialized the logger, you can use it to log messages at different levels.

```csharp
void Trace(object message, [CallerLineNumber] int line = 0);
void Debug(object message, [CallerLineNumber] int line = 0);
void Info(object message, [CallerLineNumber] int line = 0);
void Warn(object message, [CallerLineNumber] int line = 0);
void Error(object message, [CallerLineNumber] int line = 0);
void Fatal(object message, [CallerLineNumber] int line = 0);
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|`message`|`object`|N/A|The message to log.|
|`line`|`int`|`0`|The line number where the log method was called. Automatically populated by the `[CallerLineNumber]` attribute.|

### Log with an Exception

&nbsp;&nbsp;&nbsp;&nbsp;You can also log messages along with an exception to capture more context about an error.

```csharp
void Trace(object message, Exception ex, [CallerLineNumber] int line = 0);
void Debug(object message, Exception ex, [CallerLineNumber] int line = 0);
void Info(object message, Exception ex, [CallerLineNumber] int line = 0);
void Warn(object message, Exception ex, [CallerLineNumber] int line = 0);
void Error(object message, Exception ex, [CallerLineNumber] int line = 0);
void Fatal(object message, Exception ex, [CallerLineNumber] int line = 0);
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|`message`|`object`|N/A|The message to log.|
|`ex`|`Exception`|N/A|The exception associated with the log message.|
|`line`|`int`|`0`|The line number where the log method was called. Automatically populated by the `[CallerLineNumber]` attribute.|

&nbsp;&nbsp;&nbsp;&nbsp;example:

```csharp
ILogger logger = GetLogger("MyClass");

try
{
    // Some code that may throw an exception
}
catch (Exception ex)
{
    logger.Error("An error occurred while processing the request.", ex);
}
```

- The method will output the log message, exception message, and the stack trace of the exception.

## Logger Configuration

### Programmatic Configuration

&nbsp;&nbsp;&nbsp;&nbsp;You can configure the logger programmatically by creating an instance of `LoggerConfiguration` and setting its properties.

Example:

```csharp
// Configure the console output for the logger
OutputConfig console_output = new OutputConfig()
    {
        Format = LoggerFactoryConsts.DEFAULT_CONSOLE_LOG_FORMAT,
        MinLogLevel = LogLevel.INFO,
        MaxLogLevel = LogLevel.FATAL
    };

// Configure the file output for the logger
OutputConfig file_output = new OutputConfig()
    {
        IsConsole = false,
        ColorHighlight = false,
        Format = LoggerFactoryConsts.DEFAULT_FILE_LOG_FORMAT,
        MinLogLevel = LogLevel.DEBUG,
        MaxLogLevel = LogLevel.FATAL
    };
List<OutputConfig> file_outputs = new List<OutputConfig> { file_output };   // List of file outputs for the logger

// Create the logger configuration instance
ILoggerConfiguration logger_config = new LoggerConfiguration(console_output, file_outputs);

// Create the logger instance using the configuration
ILogger logger = new Logger(MethodBase.GetCurrentMethod()?.DeclaringType?.ToString() ?? typeof(Program).ToString(), logger_config);

// Use the logger instance to log messages

```

&nbsp;&nbsp;&nbsp;&nbsp;If you neither configure the logger programmatically nor use a configuration file, the logger will output error messages on the console and will continue to use its default settings. In that case, file outputs will not be created.

### File-based Configuration

&nbsp;&nbsp;&nbsp;&nbsp;If you want to use configuration file for logger, you also need to configure `App.json` for `Ryuji.App.Core` library.

Example `App.json` :

```json
{
    "Logger": {
        "LogConfig": "path/to/log/config/file.json"
    }
}
```

&nbsp;&nbsp;&nbsp;&nbsp;Then create the log configuration file at the specified path with the necessary settings for the logger.

```json
{
    "Outputs": [
        {
            "Type": "Console",
            "MinLogLevel": "WARN",
            "MaxLogLevel": "FATAL"
        },
        {
            "Type": "File",
            "LogFileName": "App.log",
            "LogFilePath": "logs",
            "Mode": "Append",
            "MinLogLevel": "TRACE",
            "MaxLogLevel": "FATAL",
            "MaxFileSize": "3MB"
        },
        {
            "Type": "File",
            "LogFileName": "Network.log",
            "LogFilePath": "smb://path/to/network/logs",
            "Mode": "Daily",
            "MinLogLevel": "INFO",
            "MaxLogLevel": "FATAL",
            "MaxFileSize": "3MB"
        }
    ],
    "NameSpaces": [
        {
            "Name": "App.TestBatch",
            "MinLogLevel": "TRACE",
            "MaxLogLevel": "FATAL"
        }
    ]
}
```
