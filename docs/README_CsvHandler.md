# CSV Handler

![NuGet Version](https://img.shields.io/nuget/v/Ryuji.CsvHandler)
![NuGet Prerelease](https://img.shields.io/nuget/vpre/Ryuji.CsvHandler)
![NuGet Downloads](https://img.shields.io/nuget/dt/Ryuji.CsvHandler)
![GitHub Last Commit](https://img.shields.io/github/last-commit/Ryuji-Hazama/Ryuji.CsvHandler)

I will show you about my `CSV Handler` library for `C#` programming language in this README file.

BTW, I don't care if you are bored or not about this README file :zany_face:

- [CSV Handler](#csv-handler)
  - [:memo: Overview](#memo-overview)
    - [:sparkles: Core Features](#sparkles-core-features)
    - [:page\_facing\_up: Supported Formats](#page_facing_up-supported-formats)
  - [:gear: Usage](#gear-usage)
    - [Adding the using Directive](#adding-the-using-directive)
    - [:open\_file\_folder: Initialization](#open_file_folder-initialization)
    - [:outbox\_tray: Reading CSV Files](#outbox_tray-reading-csv-files)
    - [:card\_index\_dividers: Reading Data as a Dictionary](#card_index_dividers-reading-data-as-a-dictionary)
    - [:inbox\_tray: Writing CSV Files](#inbox_tray-writing-csv-files)
  - [:warning: Exceptions](#warning-exceptions)

## :memo: Overview

The `CsvHandler` class is a class designed to facilitate reading from and writing to CSV (Comma-Separated Values) files. It provides a simple and efficient way to handle CSV data, allowing developers to easily manipulate and process tabular data in their applications.

### :sparkles: Core Features

- **Read CSV Files**: Load data from CSV files into a structured format for easy access and manipulation.
- **Write CSV Files**: Save data to CSV files, with options to overwrite or append to existing files.

### :page_facing_up: Supported Formats

- **CSV Files**: Comma-Separated Values (CSV) format based on [RFC 4180](https://www.rfc-editor.org/rfc/rfc4180).
- **Delimiters**: Comma (`,`), Tab (`\t`), Semicolon (`;`), and Pipe (`|`).
  - Or you can specify a custom delimiter.
- **New Lines**: CRLF (`\r\n`), CR (`\r`), and LF (`\n`).

## :gear: Usage

### Adding the using Directive

Add the following `using` directive to your C# code files:

```csharp
using Ryuji.App.Core.Csv
```

### :open_file_folder: Initialization

You can initialize a new instance of the `CsvHandler` class using the following constructor:

```csharp
class CsvHandler(
    string file_name,
    Encoding? encoding,
    Delimiter? delimiter,
    NewLine? new_line,
    bool has_header,
    List<string>? header
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|**`file_name`**|`string`|N/A|The name of the CSV file to read from or write to.|
|**`encoding`**|`Encoding?`|`UTF-8`|The character encoding to use when reading or writing the CSV file.|
|**`delimiter`**|`Delimiter?`|`Delimiter.Comma`|The character used to separate values in the CSV file.|
|**`new_line`**|`NewLine?`|`NewLine.CRLF`|The string to use for new lines in the CSV file.|
|**`has_header`**|`bool`|`true`|Indicates whether the CSV file has a header row.|
|**`header`**|`List<string>?`|`null`|The header row for the CSV file, if applicable.|

example:

```csharp
ICsvHandler csvHandler = new CsvHandler("data.csv", Encoding.UTF8, Delimiter.Comma);
```

- You can set the basic CSV handling options such as encoding, delimiter, and new line character when initializing the `CsvHandler` instance.
- You can also specify whether the CSV file has a header row and provide a custom header if needed.

### :outbox_tray: Reading CSV Files

If you want to read the CSV file as a list of rows, where each row is represented as a list of strings, you can use the `Read` method.

```csharp
List<List<string>> Read(
    bool skip_header
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|**`skip_header`**|`bool`|`false`|Indicates whether the first row is a header and should be skipped.|

example:

```csharp
using Ryuji.App.Core.Csv

class Program
{
    static void Main()
    {
        var csvReader = new CsvHandler("path/to/your/file.csv");
        List<List<string>> data = csvReader.Read();

        foreach (var row in data)
        {
            foreach (var value in row)
            {
                // Process the data value
            }
        }
    }
}
```

- The method returns a list of rows, where each row is represented as a list of strings.
- If `skip_header` is set to `true`, the first row will be skipped when reading the CSV file.

Now, you can access your data by:

```csharp
string your_value = data[0][0]; // Access the first value of the first row
```

Or process the data row by row with:

```csharp
foreach (var row in data)
{
    string your_value = row[0]; // Access the first value of the current row
} 
```

### :card_index_dividers: Reading Data as a Dictionary

If you want to read the CSV file as a list of dictionaries, where each dictionary represents a row with column names as keys, you can use the `ReadAsDictionaryList` method.

```csharp
List<Dictionary<string, string>> ReadAsDictionaryList()
```

**IMPORTANT:** The CSV file must have a header row, and `has_header` should be set to `true` when initializing the `CsvHandler` instance.

example:

```csharp
using Ryuji.App.Core.Csv

class Program
{
    static void Main()
    {
        var csvReader = new CsvHandler("path/to/your/file.csv");
        List<Dictionary<string, string>> data = csvReader.ReadAsDictionaryList();

        // Process the data as needed
    }
}
```

If your CSV file looks like this:

```csv
Name,Age,City
Alice,30,New York
Bob,25,Los Angeles
```

The `ReadAsDictionaryList` method will return a list of dictionaries like this:

```csharp
var data = new List<Dictionary<string, string>>
{
    new Dictionary<string, string>
    {
        { "row_index,", "0" },
        { "Name", "Alice" },
        { "Age", "30" },
        { "City", "New York" }
    },
    new Dictionary<string, string>
    {
        { "row_index,", "1" },
        { "Name", "Bob" },
        { "Age", "25" },
        { "City", "Los Angeles" }
    }
};
```

- The method automatically includes the row index as the first key-value pair in each dictionary.
  - The key for the row index is `"row_index,"`
  - The value is the corresponding row number starting from 0.

### :inbox_tray: Writing CSV Files

You can export a string list to a CSV file using the `Write` method of the `CsvHandler` class.

```csharp
void Write(
    List<List<string>> data_rows,
    NewLine? new_line,
    WriteMode? write_mode,
    bool write_header,
    bool force_double_quotes
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|**`data_rows`**|`List<List<string>>`|N/A|The data to be written to the CSV file, where each inner list represents a row.|
|**`new_line`**|`NewLine?`|`null`|The string to use for new lines in the CSV file. If null, the new line character set in the `CsvHandler` instance will be used.|
|**`write_mode`**|`WriteMode?`|`WriteMode.Overwrite`|Specifies whether to overwrite the existing file or append to it. Acceptable values are `WriteMode.Overwrite` for overwrite and `WriteMode.Append` for append.|
|**`write_header`**|`bool`|`true`|Indicates whether to write the header row to the CSV file.|
|**`force_double_quotes`**|`bool`|`false`|Indicates whether to force all values to be enclosed in double quotes.|

example:

```csharp
using Ryuji.App.Core.Csv

class Program
{
    static void Main()
    {
        var handler = new CsvHandler("path/to/your/file.csv");
        var data_to_write = new List<List<string>>
        {
            new List<string> { "Name", "Age", "City" },
            new List<string> { "Alice", "30", "New York" },
            new List<string> { "Bob", "25", "Los Angeles" }
        };

        handler.Write(data_to_write, NewLine.CRLF); // Overwrite the file with new data
    }
}
```

## :warning: Exceptions

|Exception|Description|
|---|---|
|`HandlerExceptions`|Base exception class for all exceptions related to the `Ryuji.CsvHandler` library.|
|`HandlerExceptions.InvalidCSVException`|Thrown when the CSV file is invalid or cannot be processed by the `Ryuji.CsvHandler` library.|
|`HandlerExceptions.InvalidArgumentException`|Thrown when an invalid argument is passed to a method in the `Ryuji.CsvHandler` library.|
