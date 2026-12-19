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
  - [:package: Importing the Library to Your Project](#package-importing-the-library-to-your-project)
    - [From NuGet](#from-nuget)
    - [From Source](#from-source)
    - [From DLL](#from-dll)
  - [:gear: Usage](#gear-usage)
    - [Adding the using Directive](#adding-the-using-directive)
    - [:open\_file\_folder: Initialization](#open_file_folder-initialization)
    - [:outbox\_tray: Reading CSV Files](#outbox_tray-reading-csv-files)
    - [:card\_index\_dividers: Reading Data as a Dictionary](#card_index_dividers-reading-data-as-a-dictionary)
    - [:inbox\_tray: Writing CSV Files](#inbox_tray-writing-csv-files)
  - [:warning: Exceptions](#warning-exceptions)
  - [:package: Build a DLL](#package-build-a-dll)
    - [:computer: Using Command Line (dotnet CLI)](#computer-using-command-line-dotnet-cli)
    - [:hammer\_and\_wrench: Using Visual Studio](#hammer_and_wrench-using-visual-studio)
  - [:bulb: Contributing](#bulb-contributing)
  - [:email: Issues](#email-issues)

## :memo: Overview

The `CSV Handler` is a `C#` library designed to facilitate reading from and writing to CSV (Comma-Separated Values) files. It provides a simple and efficient way to handle CSV data, allowing developers to easily manipulate and process tabular data in their applications.

### :sparkles: Core Features

- **Read CSV Files**: Load data from CSV files into a structured format for easy access and manipulation.
- **Write CSV Files**: Save data to CSV files, with options to overwrite or append to existing files.

### :page_facing_up: Supported Formats

- **CSV Files**: Comma-Separated Values (CSV) format based on [RFC 4180](https://www.rfc-editor.org/rfc/rfc4180).
- **Delimiters**: Comma (`,`), Tab (`\t`), Semicolon (`;`), and Pipe (`|`).
  - Or you can specify a custom delimiter.
- **New Lines**: CRLF (`\r\n`), CR (`\r`), and LF (`\n`).

## :package: Importing the Library to Your Project

To use the `CSV Handler` library in your `C#` project, follow these steps:

### From NuGet

Install the `Ryuji.CsvHandler` package from NuGet using the following command:

```bash
dotnet add package Ryuji.CsvHandler
```

or manually add the following to your `.csproj` file:

```xml
<ItemGroup>
    <PackageReference Include="Ryuji.CsvHandler" Version="0.1.1" />
    <!-- Replace 0.1.1 with the version you want to install. -->
    <!-- Or Version="*" to always use the latest version. -->
</ItemGroup>
```

Or if you are using Visual Studio, open the NuGet Package Manager and search for `Ryuji.CsvHandler`.

### From Source

1. **Clone the Repository**: Clone the repository using the following command:

   ```bash
   git clone https://github.com/Ryuji-Hazama/CsvHandler.git
   ```

2. **Add Project Reference**: Add a reference to `Ryuji.CsvHandler.csproj` in your local `C#` project.

   ```bash
   dotnet add reference path/to/Ryuji.CsvHandler/Ryuji.CsvHandler.csproj
   ```

   or manually add the following to your `.csproj` file:

   ```xml
   <ItemGroup>
       <ProjectReference Include="path\to\Ryuji.CsvHandler\Ryuji.CsvHandler.csproj" />
   </ItemGroup>
   ```

### From DLL

1. **Download the Library**: Ensure you have the `CSV Handler` library files or the compiled DLL available.
2. **Add Reference**: In your local `C#` project, add a reference to the `CSV Handler` library.
    - If you are using Visual Studio:
        - Right-click on your project in the Solution Explorer.
        - Select "Add" > "Reference..."
        - Browse to the location of the `CSV Handler` DLL and add it.
        - Or add project reference if you have the source code in your solution.
    - If you are using a different IDE (e.g., Code, Rider, etc.):
        - Edit your project file (e.g., `.csproj`) to include a reference to the `CSV Handler` library.
        - Example for `.csproj`:

          ```xml
          <ItemGroup>
              <Reference Include="CsvHandler">
                  <HintPath>path\to\CsvHandler.dll</HintPath>
              </Reference>
          </ItemGroup>
          ```

## :gear: Usage

### Adding the using Directive

Add the following `using` directive to your C# code files:

```csharp
using Ryuji.CsvHandler;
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
using Ryuji.CsvHandler;

class Program
{
    static void Main()
    {
        var csvReader = new CsvHandler("path/to/your/file.csv");
        var data = csvReader.Read();

        // Process the data as needed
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
using Ryuji.CsvHandler;

class Program
{
    static void Main()
    {
        var csvReader = new CsvHandler("path/to/your/file.csv");
        var data = csvReader.ReadAsDictionaryList();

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
using Ryuji.CsvHandler;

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

## :package: Build a DLL

To build a DLL from the `Ryuji.CsvHandler` library source code, follow these steps:

### :computer: Using Command Line (dotnet CLI)

1. **Open Command Prompt or Terminal**: Navigate to the root directory of the `Ryuji.CsvHandler` project.
2. **Set the Target Framework**: Ensure that the project file (`.csproj`) specifies the desired target framework (e.g., `<TargetFramework>net8.0</TargetFramework>`).
3. **Run the Build Command**:

    ```bash
    dotnet build
    ```

### :hammer_and_wrench: Using Visual Studio

1. **Open the Project**: Open the `Ryuji.CsvHandler` project in Visual Studio.
2. **Set the Build Configuration**:
   - Set the build configuration to `Release` for a production-ready DLL.
   - Set the target framework to the desired version of .NET (e.g., `.NET 8.0`, `.NET 10.0`, etc.).
3. **Build the Project**:
   - Go to the `Build` menu and select `Build Solution` (or press `Ctrl+Shift+B`).
   - Visual Studio will compile the project and generate the DLL file. (Usually located in the `bin\Release\netX.X` directory, where `X.X` is the target framework version.)

## :bulb: Contributing

Contributions are welcome! If you have suggestions for improvements or new features, please feel free to submit a pull request or open an issue on the Git repository.

## :email: Issues

If you encounter any issues or have suggestions for improvements, please open an issue on the Git repository: [https://github.com/Ryuji-Hazama/CsvHandler/issues](https://github.com/Ryuji-Hazama/CsvHandler/issues).

*Thank you for using the `CSV Handler` library!* :wave:  
*Happy coding!* :computer:

---

<!-- TASKPLANNER:ATTRIBUTION:START -->
This project uses [TaskPlanner](https://github.com/smekai/taskplanner) for task planning.
<!-- TASKPLANNER:ATTRIBUTION:END -->

Check [develop](https://github.com/Ryuji-Hazama/Ryuji.CsvHandler/tree/develop) branch for the latest task planning updates.
