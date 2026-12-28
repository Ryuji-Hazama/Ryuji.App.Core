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

    public string? File_Path { get; set; }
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

    #endregion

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

    #endregion

    #region Helper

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
            throw new UnknownElementTypeException($"{value?.GetType().ToString() ?? "null"} / JsonElement.Object expected.");
        else if (element.ValueKind != JsonValueKind.Object)
            throw new UnknownElementTypeException($"{element.ValueKind} / JsonElement.Object expected.");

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
            throw new UnknownElementTypeException($"{value?.GetType().ToString() ?? "null"} / JsonElement.Array expected.");
        else if (element.ValueKind != JsonValueKind.Array)
            throw new UnknownElementTypeException($"{element.ValueKind} / JsonElement.Array expected.");

        foreach (JsonElement item in element.EnumerateArray())
            result.Add(UnwrapJsonValue(item));

        return result;
    }

    #endregion

    #endregion
}

#endregion JsonHelper Class

#region IJsonHelper Interface

/// <summary>
/// Interface for a JSON helper that supports loading, saving, serializing, and deserializing JSON content.
/// </summary>
public interface IJsonHelper
{
    string? File_Path { get; set; }
    string? Json_Content { get; set; }
    string LoadJsonContent();
    T DeserializeJsonContent<T>(string? json_content = null);
    void SaveJsonContent(string json_content);
    string SerializeJsonContent(object content, bool save = true, bool ensure_ascii = false);
    object? UnwrapJsonValue(object? value);
}

#endregion IJsonHelper Interface