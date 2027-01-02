using Ryuji.App.Core.Exceptions;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace Ryuji.App.Core.Json;

#region JsonHelper Class

/// <summary>
/// Provides helper methods for working with JSON content, including loading, saving, serializing, and deserializing JSON data.
/// </summary>
public class JsonHelper : IJsonHelper
{
    #region Class Members

    /// <summary>
    /// The file path of the JSON file to work with.
    /// </summary>
    public string? File_Path { get; set; }

    /// <summary>
    /// The JSON content currently loaded in memory.
    /// </summary>
    public string? Json_Content { get; set; }

    #endregion Class Members

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the JsonHelper class with an optional file path.
    /// </summary>
    /// <param name="file_path">The file path of the JSON file to work with.</param>
    public JsonHelper(string? file_path = null)
    {
        File_Path = file_path;
    }

    #endregion Constructors

    #region Public Methods

    #region Reader

    /// <summary>
    /// Loads the JSON content from the specified file path to the memory.
    /// </summary>
    /// <returns>The loaded JSON content as a string.</returns>
    /// <exception cref="FileNotFoundException"></exception>
    public string LoadJsonContent()
    {
        if (string.IsNullOrWhiteSpace(File_Path) || !File.Exists(File_Path))
            throw new FileNotFoundException("The specified JSON file was not found.", File_Path);

        Json_Content = File.ReadAllText(File_Path);
        return Json_Content;
    }

    /// <summary>
    /// Deserializes the JSON content into an object of type T.
    /// </summary>
    /// <typeparam name="T">Target type to deserialize the JSON content into.</typeparam>
    /// <param name="json_content">The JSON content to deserialize. If null, the content will be loaded from the file.</param>
    /// <returns>An object of type T deserialized from the JSON content.</returns>
    /// <exception cref="ArgumentException"></exception>
    public T DeserializeJsonContent<T>(string? json_content = null)
    {
        if (string.IsNullOrWhiteSpace(json_content))
        {
            if (string.IsNullOrWhiteSpace(Json_Content))
                LoadJsonContent();
            json_content = Json_Content;
        }

        if (string.IsNullOrWhiteSpace(json_content))
            throw new ArgumentException("JSON content is empty.", nameof(json_content));

        return JsonSerializer.Deserialize<T>(json_content)!;
    }

    #endregion Reader

    #region Writer

    /// <summary>
    /// Saves the JSON content to the specified file path. If no content is provided, the current in-memory JSON content will be used.
    /// </summary>
    /// <param name="json_content">The JSON content to save. If null, the current in-memory JSON content will be used.</param>
    /// <exception cref="ArgumentException"></exception>
    public void SaveJsonContent(string? json_content = null)
    {
        if (json_content is null)
        {
            if (string.IsNullOrWhiteSpace(Json_Content))
                LoadJsonContent();
            json_content = Json_Content;
        }

        if (string.IsNullOrWhiteSpace(json_content))
            throw new ArgumentException("JSON content is empty.", nameof(json_content));

        if (string.IsNullOrWhiteSpace(File_Path))
            throw new ArgumentException("File path is not specified.", nameof(File_Path));

        File.WriteAllText(File_Path, json_content);
    }

    /// <summary>
    /// Serializes an object to JSON content and optionally saves it to the file.
    /// </summary>
    /// <param name="content">The object to serialize.</param>
    /// <param name="save">Indicates whether to save the serialized JSON content to the file. Defaults to true.</param>
    /// <param name="ensure_ascii">Indicates whether to ensure that the serialized JSON content contains only ASCII characters. Defaults to false.</param>
    /// <returns>The serialized JSON content as a string.</returns>
    public string SerializeJsonContent(object content, bool save = true, bool ensure_ascii = false)
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        if (!ensure_ascii)
        {
            options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        }
        options.WriteIndented = true;
        Json_Content = JsonSerializer.Serialize(content, options);
        if (save)
            SaveJsonContent(Json_Content);
        return Json_Content;
    }

    #endregion Writer

    #region Helper

    /// <summary>
    /// Unwraps the value from a JSON element, converting it to a native C# type if possible.
    /// </summary>
    /// <typeparam name="T">The expected type of the unwrapped value.</typeparam>
    /// <param name="value">The JSON value to unwrap.</param>
    /// <returns>The unwrapped value as a native C# type, or throws an exception if the type does not match.</returns>
    /// <exception cref="UnmatchedElementTypeException">Thrown when the unwrapped value does not match the expected type.</exception>
    public T? UnwrapJsonValue<T>(object? value)
    {
        object? unwrapped = UnwrapJsonValue(value);
        if (unwrapped is T result)
            return result;
        
        throw new UnmatchedElementTypeException($"Expected type {typeof(T).Name} but got {unwrapped?.GetType().Name ?? "null"}.");
    }

    /// <summary>
    /// Attempts to unwrap the value from a JSON element, converting it to a native C# type if possible.
    /// </summary>
    /// <typeparam name="T">The expected type of the unwrapped value.</typeparam>
    /// <param name="value">The JSON value to unwrap.</param>
    /// <param name="result">The unwrapped value as a native C# type, or default if the unwrapping fails.</param>
    /// <returns>True if the unwrapping was successful; otherwise, false.</returns>
    /// <exception cref="UnknownElementTypeException">Thrown when the JSON element type is unknown or unsupported.</exception>
    public bool TryUnwrapJsonValue<T>(object? value, out T? result)
    {
        try
        {
            result = UnwrapJsonValue<T>(value);
            return true;
        }
        catch (UnknownElementTypeException)
        {
            throw;
        }
        catch
        {
#if DEBUG
            throw;
#else
            result = default;
            return false;
#endif
        }
    }

    /// <summary>
    /// Unwraps the value from a JSON element, converting it to a native C# type if possible.
    /// </summary>
    /// <param name="value">The JSON value to unwrap.</param>
    /// <returns>The unwrapped value as a native C# type, or the original value if it is not a JSON element.</returns>
    /// <exception cref="ArgumentException"></exception>
    public object? UnwrapJsonValue(object? value)
    {
        if (value?.GetType() == typeof(Dictionary<string, object?>))
            return UnwrapJsonObject(value);
        else if (value?.GetType() == typeof(List<object?>))
            return UnwrapJsonArray(value);

        if (value is not JsonElement element)
            return value;

        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString() ?? string.Empty,
            JsonValueKind.Number when element.TryGetInt32(out int number) => number,
            JsonValueKind.Number when element.TryGetDouble(out double doubleNumber) => doubleNumber,
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            JsonValueKind.Object => UnwrapJsonObject(element),
            JsonValueKind.Array => UnwrapJsonArray(element),
            _ => throw new UnknownElementTypeException(element.ValueKind.ToString())
        };
    }

    #endregion Helper

    #endregion

    #region Private Methods

    /// <summary>
    /// Unwraps a JSON object, converting its properties to a dictionary of native C# types.
    /// </summary>
    /// <param name="value">The JSON object to unwrap.</param>
    /// <returns>A dictionary representing the unwrapped JSON object, or null if the value is not a JSON object.</returns>
    /// <exception cref="UnknownElementTypeException">Thrown when an unsupported JSON element type is encountered.</exception>
    private Dictionary<string, object?> UnwrapJsonObject(object? value)
    {
        Dictionary<string, object?> result = new Dictionary<string, object?>();

        // If the value is already a dictionary, unwrap its values directly.
        if (value?.GetType() == typeof(Dictionary<string, object?>))
        {
            foreach (var kvp in (Dictionary<string, object?>)value)
                result[kvp.Key] = UnwrapJsonValue(kvp.Value);
            return result;
        }

        if (value is not JsonElement element)
            throw new UnknownElementTypeException($"{value?.GetType().ToString() ?? "null"} / JsonValueKind.Object expected.");
        else if (element.ValueKind != JsonValueKind.Object)
            throw new UnknownElementTypeException($"{element.ValueKind} / JsonValueKind.Object expected.");

        foreach (JsonProperty property in element.EnumerateObject())
            result[property.Name] = UnwrapJsonValue(property.Value);

        return result;
    }

    /// <summary>
    /// Unwraps a JSON array, converting its elements to a list of native C# types.
    /// </summary>
    /// <param name="value">The JSON array to unwrap.</param>
    /// <returns>A list representing the unwrapped JSON array, or null if the value is not a JSON array.</returns>
    /// <exception cref="UnknownElementTypeException">Thrown when an unsupported JSON element type is encountered.</exception>
    private List<object?> UnwrapJsonArray(object? value)
    {
        List<object?> result = new List<object?>();

        // If the value is already a list, unwrap its elements directly.
        if (value?.GetType() == typeof(List<object?>))
        {
            foreach (var item in (List<object?>)value)
                result.Add(UnwrapJsonValue(item));
            return result;
        }

        if (value is not JsonElement element)
            throw new UnknownElementTypeException($"{value?.GetType().ToString() ?? "null"} / JsonValueKind.Array expected.");
        else if (element.ValueKind != JsonValueKind.Array)
            throw new UnknownElementTypeException($"{element.ValueKind} / JsonValueKind.Array expected.");

        foreach (JsonElement item in element.EnumerateArray())
            result.Add(UnwrapJsonValue(item));

        return result;
    }

    #endregion
}

#endregion JsonHelper Class

#region IJsonHelper Interface

/// <summary>
/// Interface for a JSON helper that supports loading, saving, serializing, and deserializing JSON content.
/// </summary>
public interface IJsonHelper
{
    /// <summary>
    /// The file path of the JSON file to work with.
    /// </summary>
    string? File_Path { get; set; }

    /// <summary>
    /// The JSON content currently loaded in memory.
    /// </summary>
    string? Json_Content { get; set; }

    /// <summary>
    /// Loads the JSON content from the file specified by <see cref="File_Path"/>.
    /// </summary>
    /// <returns>The loaded JSON content as a string.</returns>
    string LoadJsonContent();

    /// <summary>
    /// Deserializes the JSON content into an object of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type to deserialize the JSON content into.</typeparam>
    /// <param name="json_content">The JSON content to deserialize. If null, uses the currently loaded <see cref="Json_Content"/>.</param>
    /// <returns>The deserialized object of type <typeparamref name="T"/>.</returns>
    T DeserializeJsonContent<T>(string? json_content = null);

    /// <summary>
    /// Saves the specified JSON content to the file specified by <see cref="File_Path"/>.
    /// </summary>
    /// <param name="json_content">The JSON content to save.</param>
    void SaveJsonContent(string json_content);

    /// <summary>
    /// Serializes the specified object into JSON content.
    /// </summary>
    /// <param name="content">The object to serialize.</param>
    /// <param name="save">Indicates whether to save the serialized JSON content to the file specified by <see cref="File_Path"/>. Defaults to true.</param>
    /// <param name="ensure_ascii">Indicates whether to ensure that the serialized JSON content contains only ASCII characters. Defaults to false.</param>
    /// <returns>The serialized JSON content as a string.</returns>
    string SerializeJsonContent(object content, bool save = true, bool ensure_ascii = false);

    /// <summary>
    /// Unwraps a JSON value, converting it to a native C# type if possible.
    /// </summary>
    /// <typeparam name="T">The expected type of the unwrapped value.</typeparam>
    /// <param name="value">The JSON value to unwrap.</param>
    /// <returns>The unwrapped value as a native C# type, or throws an exception if the type does not match.</returns>
    /// <exception cref="UnmatchedElementTypeException">Thrown when the unwrapped value does not match the expected type.</exception>
    T? UnwrapJsonValue<T>(object? value);

    /// <summary>
    /// Attempts to unwrap a JSON value, converting it to a native C# type if possible.
    /// </summary>
    /// <typeparam name="T">The expected type of the unwrapped value.</typeparam>
    /// <param name="value">The JSON value to unwrap.</param>
    /// <param name="result">The unwrapped value as a native C# type, or default if the unwrapping fails.</param>
    /// <returns>True if the unwrapping was successful; otherwise, false.</returns>
    /// <exception cref="UnmatchedElementTypeException">Thrown when the unwrapped value does not match the expected type.</exception>
    bool TryUnwrapJsonValue<T>(object? value, out T? result);

    /// <summary>
    /// Unwraps a JSON value, converting it to a native C# type.
    /// </summary>
    /// <param name="value">The JSON value to unwrap.</param>
    /// <returns>The unwrapped value as a native C# type, or null if the value is null.</returns>
    object? UnwrapJsonValue(object? value);
}

#endregion IJsonHelper Interface