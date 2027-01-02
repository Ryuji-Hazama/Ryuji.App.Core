using Ryuji.App.Core.Consts;
using Ryuji.App.Core.Containers;
using Ryuji.App.Core.Json;

namespace Ryuji.App.Core.LoggerFactory;

#region Enums

/// <summary>
/// Defines the types of outputs available for logging.
/// </summary>
public enum OutputType
{
    /// <summary>
    /// Output log messages to the console.
    /// </summary>
    Console,
    /// <summary>
    /// Output log messages to a file.
    /// </summary>
    File,
    /// <summary>
    /// No output target is configured.
    /// </summary>
    Unset
}

/// <summary>
/// Defines the modes for handling log files.
/// </summary>
public enum LogFileMode
{
    /// <summary>
    /// Append log messages to the existing log file. Automatically roll over to a new file when the maximum file size is reached.
    /// </summary>
    Append,
    /// <summary>
    /// Overwrite the existing log file without rolling over to a new file when the maximum file size is reached.
    /// </summary>
    Overwrite,
    /// <summary>
    /// Create a new log file for each day.
    /// </summary>
    Daily
}

#endregion Enums

#region LoggerConfiguration Class

/// <summary>
/// Represents the configuration for the logger, including output settings and namespaces.
/// This class implements the <see cref="ILoggerConfiguration"/> interface.
/// </summary>
public class LoggerConfiguration : ILoggerConfiguration
{
    #region Class Members

    /// <summary>
    /// Configuration for console output.
    /// </summary>
    public OutputConfig ConsoleOutput { get; set; } = new OutputConfig(){ Format = LoggerFactoryConsts.DEFAULT_CONSOLE_LOG_FORMAT };
    /// <summary>
    /// Configuration for file outputs.
    /// </summary>
    public List<OutputConfig> FileOutputs { get; set; } = new List<OutputConfig>();
    /// <summary>
    /// List of namespace specific logging configurations.
    /// </summary>
    public readonly List<NameSpace> NameSpaces = new List<NameSpace>();

    #endregion Class Members

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="LoggerConfiguration"/> class.
    /// </summary>
    public LoggerConfiguration(string? log_config_path = null)
    {
        LoadLoggerConfig(log_config_path);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LoggerConfiguration"/> class with the specified console output, file outputs, and namespace configurations.
    /// </summary>
    /// <param name="console_output">The configuration for console output.</param>
    /// <param name="file_outputs">The configurations for file outputs.</param>
    /// <param name="name_spaces">The namespace specific logging configurations.</param>
    public LoggerConfiguration(OutputConfig console_output, List<OutputConfig>? file_outputs = null, List<NameSpace>? name_spaces = null)
    {
        ConsoleOutput = console_output;
        FileOutputs = file_outputs ?? new List<OutputConfig>();
        NameSpaces.AddRange(name_spaces ?? new List<NameSpace>());
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LoggerConfiguration"/> class with the specified file outputs and namespace configurations.
    /// </summary>
    /// <param name="file_outputs">The configurations for file outputs.</param>
    /// <param name="name_spaces">The namespace specific logging configurations.</param>
    public LoggerConfiguration(List<OutputConfig> file_outputs, List<NameSpace>? name_spaces = null)
    {
        FileOutputs = file_outputs;
        NameSpaces.AddRange(name_spaces ?? new List<NameSpace>());
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LoggerConfiguration"/> class with the specified namespace configurations.
    /// </summary>
    /// <param name="name_spaces">The namespace specific logging configurations.</param>
    public LoggerConfiguration(List<NameSpace> name_spaces)
    {
        NameSpaces.AddRange(name_spaces);
    }

    #endregion Constructor

    #region Public Methods

    /// <summary>
    /// Loads the logger configuration from the specified path or the default configuration.
    /// </summary>
    /// <param name="log_config_path">The path to the logger configuration file. If null, the default configuration will be used.</param>
    /// <exception cref="ArgumentException">Thrown when the specified log configuration file cannot be loaded or parsed.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the log configuration file contains unsupported or invalid settings.</exception>
    public void LoadLoggerConfig(string? log_config_path = null)
    {
        try
        {
            Config config = App.ConfigManager.GetConfig();
            string? log_config_json = log_config_path ?? config.Logger.LogConfig;
            ConfigurationFile logger_config = LoadConfigFromJson(log_config_json);
            LoadOutputSettings(logger_config.Outputs);
            LoadNameSpaceSettings(logger_config.NameSpaces);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{LoggerFactoryConsts.COLOR_ERROR}Error loading logger configuration: {ex.Message}{LoggerFactoryConsts.COLOR_RESET}");
        }
    }

    /// <summary>
    /// Finds the minimum log level for the specified output and target namespace, considering both the output's configured minimum log level and any namespace-specific overrides.
    /// </summary>
    /// <param name="output_log_level">The output log level for which to determine the minimum log level.</param>
    /// <param name="target_namespace">The target namespace for which to determine the minimum log level.</param>
    /// <param name="ns">An optional namespace object to use for determining the minimum log level. If null, the namespace will be looked up based on the target namespace.</param>
    /// <returns>The minimum log level for the specified output. If a namespace-specific override exists, it will be returned; otherwise, the output's configured minimum log level will be returned.</returns>
    public LogLevel FindMinLogLevel(LogLevel output_log_level, string target_namespace, NameSpace? ns = null)
    {
        ns ??= FindNameSpace(target_namespace);
        if (ns != null) return ns.MinLogLevel;
        else return output_log_level;
    }

    /// <summary>
    /// Finds the maximum log level for the specified output log level and target namespace, considering both the output's configured maximum log level and any namespace-specific overrides.
    /// </summary>
    /// <param name="output_log_level">The output log level for which to determine the maximum log level.</param>
    /// <param name="target_namespace">The target namespace for which to determine the maximum log level.</param>
    /// <param name="ns">An optional namespace object to use for determining the maximum log level. If null, the namespace will be looked up based on the target namespace.</param>
    /// <returns>The maximum log level for the specified output. If a namespace-specific override exists, it will be returned; otherwise, the output's configured maximum log level will be returned.</returns>
    public LogLevel FindMaxLogLevel(LogLevel output_log_level, string target_namespace, NameSpace? ns = null)
    {
        ns ??= FindNameSpace(target_namespace);
        if (ns != null) return ns.MaxLogLevel;
        else return output_log_level;
    }

    /// <summary>
    /// Finds the log settings for the namespace that matches the specified target namespace.
    /// </summary>
    /// <param name="target_namespace">The target namespace for which to find the corresponding namespace object.</param>
    /// <returns>The NameSpace object that matches the specified target namespace, or null if no match is found.</returns>
    public NameSpace? FindNameSpace(string target_namespace)
    {
        foreach (var nameSpace in NameSpaces)
            if (target_namespace.StartsWith(nameSpace.Name))
                return nameSpace;

        return null;
    }

    /// <summary>
    /// Converts an object representing a log level into a LogLevel enum value.
    /// </summary>
    /// <param name="log_level">The object representing the log level to convert.</param>
    /// <param name="log_level_out">The output parameter that will contain the converted LogLevel enum value if the conversion is successful.</param>
    /// <returns>True if the conversion was successful; otherwise, false.</returns>
    /// <exception cref="ArgumentException">Thrown when the log level cannot be converted to a LogLevel enum value.</exception>
    public static bool TryConvertObjectToLogLevel(object log_level, out LogLevel log_level_out)
    {
        try
        {
            if (JsonHelper.UnwrapJsonValue(log_level) is null)
                throw new ArgumentNullException(nameof(log_level), "Log level cannot be null.");

            if (JsonHelper.TryUnwrapJsonValue<LogLevel>(log_level, out var unwrapped_log_level))
            {
                log_level_out = unwrapped_log_level;
                return true;
            }
            else if (JsonHelper.TryUnwrapJsonValue<string>(log_level, out var unwrapped_log_level_string))
            {
                if (string.IsNullOrEmpty(unwrapped_log_level_string))
                    throw new ArgumentNullException(nameof(log_level), "Log level string cannot be null or empty.");
                else
                {
                    log_level_out = (LogLevel)Enum.Parse(typeof(LogLevel), unwrapped_log_level_string, ignoreCase: true);
                    return true;
                }
            }
            else if (JsonHelper.TryUnwrapJsonValue<int>(log_level, out var unwrapped_log_level_int))
            {
                log_level_out = (LogLevel)unwrapped_log_level_int;
                return true;
            }
            else
                throw new InvalidOperationException($"Unsupported log level type: {log_level.GetType()}");
        }
        catch
        {
            Console.WriteLine($"{LoggerFactoryConsts.COLOR_WARN}Failed to convert log level: {log_level}.{LoggerFactoryConsts.COLOR_RESET}");
            log_level_out = default;
            return false;
        }
    }

    #endregion Public Methods

    #region Private Methods

    private ConfigurationFile LoadConfigFromJson(string? log_config_json)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(log_config_json) || !File.Exists(log_config_json))
                throw new InvalidOperationException($"Logger configuration file not found: {log_config_json}");

            IJsonHelper helper = new JsonHelper(log_config_json);
            var logger_config = helper.DeserializeJsonContent<ConfigurationFile>();

            if (logger_config is null)
                throw new InvalidOperationException($"Failed to deserialize logger configuration from file: {log_config_json}");

            return logger_config;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{LoggerFactoryConsts.COLOR_ERROR}Error loading logger configuration from JSON: {ex.Message}{LoggerFactoryConsts.COLOR_RESET}");
            return new ConfigurationFile(); // Return an empty configuration in case of error
        }
    }

    private void LoadOutputSettings(List<ConfigurationFile.Output> outputs)
    {
        foreach (var output in outputs)
        {
            try
            {
                OutputType output_type = ObjectToOutputType(output.Type);

                if (!TryConvertObjectToLogLevel(output.MinLogLevel, out LogLevel min_log_level))
                {
                    Console.WriteLine($"{LoggerFactoryConsts.COLOR_WARN}Failed to parse MinLogLevel for output '{output.Type}'. Using default MinLogLevel.{LoggerFactoryConsts.COLOR_RESET}");
                    min_log_level = LoggerFactoryConsts.DEFAULT_MIN_LOG_LEVEL;
                }
                if (!TryConvertObjectToLogLevel(output.MaxLogLevel, out LogLevel max_log_level))
                {
                    Console.WriteLine($"{LoggerFactoryConsts.COLOR_WARN}Failed to parse MaxLogLevel for output '{output.Type}'. Using default MaxLogLevel.{LoggerFactoryConsts.COLOR_RESET}");
                    max_log_level = LoggerFactoryConsts.DEFAULT_MAX_LOG_LEVEL;
                }
                LogLevel minLogLevel = min_log_level;
                LogLevel maxLogLevel = max_log_level;

                if (output_type == OutputType.Console)
                {
                    ConsoleOutput.IsConsole = true;
                    ConsoleOutput.MinLogLevel = minLogLevel;
                    ConsoleOutput.MaxLogLevel = maxLogLevel;
                    ConsoleOutput.Format = output.Format ?? LoggerFactoryConsts.DEFAULT_CONSOLE_LOG_FORMAT;
                    ConsoleOutput.TimestampFormat = output.TimestampFormat ?? LoggerFactoryConsts.DEFAULT_DATETIME_FORMAT;
                    ConsoleOutput.ColorHighlight = output.ColorHighlight;
                }
                else if (output_type == OutputType.File)
                {
                    if (string.IsNullOrWhiteSpace(output.LogFileName) || string.IsNullOrWhiteSpace(output.LogFilePath))
                        throw new InvalidOperationException("Log file name and path must be specified for file outputs.");

                    if (!Directory.Exists(output.LogFilePath))
                        Directory.CreateDirectory(output.LogFilePath);

                    // Convert values to appropriate types
                    LogFileMode logFileMode = ObjectToLogFileMode(output.Mode);
                    long maxFileSize = ObjectToMaxFileSize(output.MaxFileSize);

                    if (maxFileSize > 0 && maxFileSize < 100)   // Extremely small file size might cause a problem with log rotation.
                        throw new InvalidOperationException("Maximum file size must be at least 100 bytes if specified.");

                    FileOutputs.Add(new OutputConfig
                    {
                        IsConsole = false,
                        MinLogLevel = minLogLevel,
                        MaxLogLevel = maxLogLevel,
                        LogFileName = output.LogFileName,
                        LogFilePath = output.LogFilePath,
                        Mode = logFileMode,
                        MaxFileSize = maxFileSize,
                        Format = output.Format ?? LoggerFactoryConsts.DEFAULT_FILE_LOG_FORMAT,
                        TimestampFormat = output.TimestampFormat ?? LoggerFactoryConsts.DEFAULT_DATETIME_FORMAT
                    });
                }
                else
                {
                    throw new InvalidOperationException($"Unsupported output type: {output.Type}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{LoggerFactoryConsts.COLOR_ERROR}Error configuring logger output: {ex.Message}{LoggerFactoryConsts.COLOR_RESET}");
            }
        }
    }

    #region Helper Methods

    private OutputType ObjectToOutputType(object output_type)
    {
        try
        {
            if (JsonHelper.UnwrapJsonValue(output_type) is null)
                throw new ArgumentNullException(nameof(output_type), "Output type cannot be null.");

            if (JsonHelper.TryUnwrapJsonValue<OutputType>(output_type, out var unwrapped_output_type))
                return unwrapped_output_type;
            else if (JsonHelper.TryUnwrapJsonValue<string>(output_type, out var unwrapped_output_type_string))
                if (string.IsNullOrEmpty(unwrapped_output_type_string))
                    throw new ArgumentNullException(nameof(output_type), "Output type string cannot be null or empty.");
                else
                    return (OutputType)Enum.Parse(typeof(OutputType), unwrapped_output_type_string, ignoreCase: true);
            else if (JsonHelper.TryUnwrapJsonValue<int>(output_type, out var unwrapped_output_type_int))
                return (OutputType)unwrapped_output_type_int;
            else
                throw new InvalidOperationException($"Unsupported output type format: {output_type}");
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Failed to convert output type: [{output_type}]: {ex.Message}", ex);
        }
    }

    private LogFileMode ObjectToLogFileMode(object log_file_mode)
    {
        try
        {
            if (JsonHelper.UnwrapJsonValue(log_file_mode) is null)
                throw new ArgumentNullException(nameof(log_file_mode), "Log file mode cannot be null.");

            if (JsonHelper.TryUnwrapJsonValue<LogFileMode>(log_file_mode, out var unwrapped_log_file_mode))
                return unwrapped_log_file_mode;
            else if (JsonHelper.TryUnwrapJsonValue<string>(log_file_mode, out var unwrapped_log_file_mode_string))
                if (string.IsNullOrEmpty(unwrapped_log_file_mode_string))
                    throw new ArgumentNullException(nameof(log_file_mode), "Log file mode string cannot be null or empty.");
                else
                    return (LogFileMode)Enum.Parse(typeof(LogFileMode), unwrapped_log_file_mode_string, ignoreCase: true);
            else if (JsonHelper.TryUnwrapJsonValue<int>(log_file_mode, out var unwrapped_log_file_mode_int))
                return (LogFileMode)unwrapped_log_file_mode_int;
            else
                throw new InvalidOperationException($"Unsupported log file mode format: {log_file_mode}");
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Failed to convert log file mode: [{log_file_mode}]: {ex.Message}", ex);
        }
    }

    private int ObjectToMaxFileSize(object max_file_size)
    {
        try
        {
            if (JsonHelper.UnwrapJsonValue(max_file_size) is null)
                throw new ArgumentNullException(nameof(max_file_size), "Max file size cannot be null.");

            if (JsonHelper.TryUnwrapJsonValue<int>(max_file_size, out var unwrapped_max_file_size_int))
                return unwrapped_max_file_size_int;
            else if (JsonHelper.TryUnwrapJsonValue<string>(max_file_size, out var unwrapped_max_file_size_string))
            {
                if (string.IsNullOrEmpty(unwrapped_max_file_size_string))
                    throw new ArgumentNullException(nameof(max_file_size), "Max file size string cannot be null or empty.");

                string size_str = unwrapped_max_file_size_string.ToUpper();
                if (size_str.EndsWith("KB") || size_str.EndsWith("K"))
                {
                    double size_value = double.Parse(size_str.TrimEnd('K', 'B')) * 1024;
                    return (int)size_value;
                }
                else if (size_str.EndsWith("MB") || size_str.EndsWith("M"))
                {
                    double size_value = double.Parse(size_str.TrimEnd('M', 'B')) * 1024 * 1024;
                    return (int)size_value;
                }
                else if (size_str.EndsWith("GB") || size_str.EndsWith("G"))
                {
                    double size_value = double.Parse(size_str.TrimEnd('G', 'B')) * 1024 * 1024 * 1024;
                    return (int)size_value;
                }
                else if (size_str.EndsWith("B"))
                {
                    double size_value = double.Parse(size_str.TrimEnd('B'));
                    return (int)size_value;
                }
                else
                {
                    return int.Parse(size_str); // Assume it's in bytes if no unit is specified
                }
            }
            else
                throw new InvalidOperationException($"Unsupported max file size format: {max_file_size}");
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Failed to convert max file size: {max_file_size}", ex);
        }
    }

    private void LoadNameSpaceSettings(List<ConfigurationFile.NameSpace> nameSpaces)
    {
        if (nameSpaces != null && nameSpaces.Count > 0)
        {
            foreach (var nameSpace in nameSpaces)
            {
                try
                {
                    NameSpace ns = new NameSpace
                    {
                        Name = nameSpace.Name
                    };

                    if (!TryConvertObjectToLogLevel(nameSpace.MinLogLevel, out LogLevel ns_min_log_level))
                    {
                        Console.WriteLine($"{LoggerFactoryConsts.COLOR_WARN}Failed to parse MinLogLevel for namespace '{nameSpace.Name}'. Using default MinLogLevel.{LoggerFactoryConsts.COLOR_RESET}");
                        ns.MinLogLevel = LoggerFactoryConsts.DEFAULT_MIN_LOG_LEVEL;
                    }
                    else
                        ns.MinLogLevel = ns_min_log_level;

                    if (!TryConvertObjectToLogLevel(nameSpace.MaxLogLevel, out LogLevel ns_max_log_level))
                    {
                        Console.WriteLine($"{LoggerFactoryConsts.COLOR_WARN}Failed to parse MaxLogLevel for namespace '{nameSpace.Name}'. Using default MaxLogLevel.{LoggerFactoryConsts.COLOR_RESET}");
                        ns.MaxLogLevel = LoggerFactoryConsts.DEFAULT_MAX_LOG_LEVEL;
                    }
                    else
                        ns.MaxLogLevel = ns_max_log_level;

                    NameSpaces.Add(ns);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{LoggerFactoryConsts.COLOR_ERROR}Error loading namespace settings: {ex.Message}{LoggerFactoryConsts.COLOR_RESET}");
                }
            }
        }
    }

    #endregion Helper Methods

    #endregion Private Methods
}

#endregion LoggerConfiguration Class

#region ILoggerConfiguration Interface

/// <summary>
/// Defines the contract for logger configurations, including output settings and methods for determining log levels.
/// </summary>
public interface ILoggerConfiguration
{
    /// <summary>
    /// Gets or sets the configuration for console output.
    /// </summary>
    OutputConfig ConsoleOutput { get; set; }

    /// <summary>
    /// Gets or sets the list of configurations for file outputs.
    /// </summary>
    List<OutputConfig> FileOutputs { get; set; }

    /// <summary>
    /// Loads the logger configuration from the specified path.
    /// </summary>
    /// <param name="logger_config_path">The path to the logger configuration file. If null, a default path will be used.</param>
    void LoadLoggerConfig(string? logger_config_path = null);

    /// <summary>
    /// Finds the minimum log level for the specified output and target namespace.
    /// </summary>
    /// <param name="output_log_level">The log level configured for the output.</param>
    /// <param name="target_namespace">The target namespace for which to find the minimum log level.</param>
    /// <param name="ns">An optional namespace object to use for determining the minimum log level. If null, the namespace will be looked up based on the target namespace.</param>
    /// <returns>The minimum log level for the specified output. If a namespace-specific override exists, it will be returned; otherwise, the output's configured minimum log level will be returned.</returns>
    LogLevel FindMinLogLevel(LogLevel output_log_level, string target_namespace, NameSpace? ns = null);

    /// <summary>
    /// Finds the maximum log level for the specified output and target namespace.
    /// </summary>
    /// <param name="output_log_level">The log level configured for the output.</param>
    /// <param name="target_namespace">The target namespace for which to find the maximum log level.</param>
    /// <param name="ns">An optional namespace object to use for determining the maximum log level. If null, the namespace will be looked up based on the target namespace.</param>
    /// <returns>The maximum log level for the specified output. If a namespace-specific override exists, it will be returned; otherwise, the output's configured maximum log level will be returned.</returns>
    LogLevel FindMaxLogLevel(LogLevel output_log_level, string target_namespace, NameSpace? ns = null);

    /// <summary>
    /// Finds the log settings for the namespace that matches the specified target namespace.
    /// </summary>
    /// <param name="target_namespace">The target namespace for which to find the corresponding namespace object.</param>
    /// <returns>The NameSpace object that matches the specified target namespace, or null if no match is found.</returns>
    NameSpace? FindNameSpace(string target_namespace);
}

#endregion ILoggerConfiguration Interface