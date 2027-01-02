# Json Helper

&nbsp;&nbsp;&nbsp;&nbsp;The Json Helper provides utility methods for working with JSON data in the application. It simplifies common tasks such as serialization, deserialization, and manipulation of JSON objects.

- [Json Helper](#json-helper)
  - [Usage](#usage)
    - [Class Initialization](#class-initialization)
    - [Read the JSON File Contents](#read-the-json-file-contents)
    - [Load JSON Content form the File](#load-json-content-form-the-file)
    - [Selialize a DTO data as a JSON String](#selialize-a-dto-data-as-a-json-string)
    - [Save JSON Content to the File](#save-json-content-to-the-file)
    - [Unwrap JSON Object Value](#unwrap-json-object-value)
    - [Try Unwrap JSON Object Value](#try-unwrap-json-object-value)
  - [Exceptions](#exceptions)

## Usage

&nbsp;&nbsp;&nbsp;&nbsp;To use the class, you need to add a reference to the `Ryuji.App.Core.Json` namespace in your project.

```csharp
using Ryuji.App.Core.Json;
```

### Class Initialization

```csharp
class JsonHelper(
  string? file_path
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|**`file_path`**|`string`|`null`|Json file path to read and write.|

- You also can set the file path after you initialize the class.

```csharp
IJsonHelper helper = JsonHelper();
helper.File_Path = "your/json/file.json";
```

### Read the JSON File Contents

&nbsp;&nbsp;&nbsp;&nbsp;You can read and deserialize the JSON fole contents as a DTO class:

```csharp
T DeserializeJsonContent<T>(
  string? json_conten
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|**`json_content`**|`string`|`null`|A JSON string to deserialize (optional)|

example:

```csharp
public class YourDataClass {
  public string Name { get; set; } = string.Empty;
  public int Age { get; set; }
  public string City { get; set; } = string.Empty;
}

public static class Program {
  public void ReadJsonContents() {
    IJsonHelper helper = new JsonHelper("path/to/your/json/file.json");
    YourDataClass data = helper.DeserializeJsonContent<YourDataClass>();
  }
}
```

- If the `json_content` is `null`, the method deserializes the JSON file content which specified in the instance.
- If you set a JSON string in its parameter, the method deserializes the string.

example:

```csharp
public class YourDataClass {
  public string Name { get; set; } = string.Empty;
  public int Age { get; set; }
  public string City { get; set; } = string.Empty;
}

public static class Program {
  public void Main(string[]? args) {
    string json_string = "{\"Name\": \"Adam\", \"Age\": 29, \"City\": \"Los Angels\"}"
    IJsonHelper helper = new JsonHelper();
    YourDataClass data = helper.DeserializeJsonContent<YourDataClass>();
  }
}
```

### Load JSON Content form the File

&nbsp;&nbsp;&nbsp;&nbsp;You can load a JSON content from the file into the class instance manually.

```csharp
string LoadJsonContent()
```

- The method loads the JSON content into `JsonHelper.Json_Content` as a string and returns its string.

### Selialize a DTO data as a JSON String

&nbsp;&nbsp;&nbsp;&nbsp;You can serialize a DTO data as a JSON string.

```csharp
string SerializeJsonContent(
  object content,
  bool save,
  bool ensure_ascii
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|**content**|`object`|N/A|DTO data to serialize.|
|**save**|`bool`|`true`|Indicates whether save data to the file.|
|**ensure_ascii**|`bool`|`false`|Indicates whether ensure ASCII character.|

example:

```csharp
public class YourDataClass {
  public string Name { get; set; } = string.Empty;
  public int Age { get; set; }
  public string City { get; set; } = string.Empty;
}

public static class Program {
  public void Main(string[]? args) {
    YourDataClass data = new YourDataClass() {
      Name = "Adam",
      Age = 29,
      City = "Los Angels"
    };

    IJsonHelper helper = new JsonHelper("path/to/your/json/file.json");
    string json_string = helper.SerializeJsonContent(data);
  }
}
```

- The method saves the data as a JSON string to the file and the class member `Json_Content` is updated with the JSON string, and returns the JSON string.
- If you set the `save` parameter to `false`, the method will not save the data to the file.
- If you set the `ensure_ascii` parameter to `true`, the method will ensure that the JSON string contains only ASCII characters.

example:

```csharp
public class YourDataClass {
  public string Name { get; set; } = string.Empty;
  public int Age { get; set; }
  public string City { get; set; } = string.Empty;
}

public static class Program {
  public void Main(string[]? args) {
    YourDataClass data = new YourDataClass() {
      Name = "太郎",
      Age = 29,
      City = "東京"
    };

    IJsonHelper helper = new JsonHelper();
    string json_string = helper.SerializeJsonContent(data, ensure_ascii: true);
  }
}
```

The file content created by the code above will be looked like this:

```json
{
  "Name": "\u592A\u90CE",
  "Age": 29,
  "City": "\u6771\u4EAC"
}
```

### Save JSON Content to the File

&nbsp;&nbsp;&nbsp;&nbsp;You can save the JSON content to the file manually.

```csharp
void SaveJsonContent(
  string? json_content
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|**json_content**|`string?`|`JsonHelper.Json_Content`|The JSON content to save to the file.|

- The method saves the JSON content specified by the `json_content` parameter to the file.
- If the `json_content` parameter is `null`, the method will use the class member `Json_Content` as the content to save.

example:

```csharp
string json_content = "{\"Name\":\"Adam\",\"Age\":29,\"City\":\"Los Angels\"}";
IJsonHelper helper = new JsonHelper("path/to/your/json/file.json");
helper.SaveJsonContent(json_content);
```

### Unwrap JSON Object Value

&nbsp;&nbsp;&nbsp;&nbsp;When you deserialized the JSON content into an object, you need to unwrap the JSON object value to native `C#` types to access the individual properties.

```csharp
object? UnwrapJsonValue(
  object? value
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|**value**|`object?`|`null`|The JSON object value to unwrap.|

example:

```csharp
public class YourDataClass {
  public string Name { get; set; } = string.Empty;
  public object? Age { get; set; }  // This property is of type object? to demonstrate unwrapping JSON values.
  public string City { get; set; } = string.Empty;
}

public static class Program {
  public void Main(string[]? args) {
    string json_content = "{\"Name\":\"Adam\",\"Age\":29,\"City\":\"Los Angels\"}";
    IJsonHelper helper = new JsonHelper();
    YourDataClass? data = helper.DeserializeJsonContent<YourDataClass>(json_content);
    
    if (data is not null) {

      // Unwrap the Age property to a native C# type.
      object? unwrapped_age = helper.UnwrapJsonValue(data.Age) ?? 0;
      object unwrapped_age_type = unwrapped_age?.GetType();
      int age;

      // Cast the unwrapped value to the appropriate native C# type.
      if (unwrapped_age_type is Type t && t == typeof(int)) 
        age = (int)unwrapped_age;
      else if (unwrapped_age_type is Type t2 && t2 == typeof(string)){
        bool success = int.TryParse((string)unwrapped_age, out age);
        if (!success) age = -1;
      else
        age = -1;

      // Now you can use the unwrapped age value as a native C# int.
    }
  }
}
```

&nbsp;&nbsp;&nbsp;&nbsp;The method above allows you and the users to set the `Age` property in the JSON string both as a number or as a string.

&nbsp;&nbsp;&nbsp;&nbsp;If you want to access the JSON contents as `Dictionary<string, object?>`:

```csharp

string json_content = "{\"Name\":\"Adam\",\"Age\":29,\"City\":\"Los Angels\"}";
IJsonHelper helper = new JsonHelper();
Dictionary<string, object?>? data = helper.DeserializeJsonContent<Dictionary<string, object?>?>(json_content);
```

&nbsp;&nbsp;&nbsp;&nbsp;Now, you can access the individual properties of the JSON content through the dictionary.

### Try Unwrap JSON Object Value

&nbsp;&nbsp;&nbsp;&nbsp;The `TryUnwrapJsonValue<T>` method attempts to safely extract a value of type `T` from a JSON element. It returns a boolean indicating whether the unwrapping was successful, and outputs the resulting value if successful.

```csharp
bool TryUnwrapJsonValue<T>(
  object? value,
  out T? result
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|`value`|`object?`|None|The JSON element to be unwrapped.|
|`result`|`out T?`|None|The resulting value if the unwrapping is successful.|

- If the unwrapping is successful, the method returns `true` and the `result` parameter contains the unwrapped value.
- If the unwrapping fails, the method returns `false` and the `result` parameter is set to the default value for type `T`.

example:

```csharp
public class YourDataClass {
  public string Name { get; set; } = string.Empty;
  public object? Age { get; set; }  // This property is of type object? to demonstrate unwrapping JSON values.
  public string City { get; set; } = string.Empty;
}

public static class Program {
  public void Main(string[]? args) {
    string json_content = "{\"Name\":\"Adam\",\"Age\":29,\"City\":\"Los Angels\"}";
    IJsonHelper helper = new JsonHelper();
    YourDataClass? data = helper.DeserializeJsonContent<YourDataClass>(json_content);
    
    if (data is not null) {

      // Try to unwrap the Age property to a native C# type.
      if (!helper.TryUnwrapJsonValue<int>(data.Age, out int age)) 
        if (!helper.TryUnwrapJsonValue<string>(data.Age, out string age_str) && !int.TryParse(age_str, out age))
          age = -1;

      // Now you can use the unwrapped age value as a native C# int.
    }
  }
}
```

## Exceptions

&nbsp;&nbsp;&nbsp;&nbsp;The `JsonHelper` class may throw the following exceptions during its operations:

| Exception | Description |
| --- | --- |
| `JsonHelperExceptions` | Base exception class for all exceptions thrown by the `JsonHelper` class. |
| `UnknownElementTypeException` | Thrown when an unsupported JSON element type is encountered during unwrapping. |
| `UnmatchedElementTypeException` | Thrown when the unwrapped value does not match the expected type. |
