using Ryuji.App.Core.Exceptions;
using System.Text;

namespace Ryuji.App.Core.Csv;

/// <summary>
/// Delimiter used in the CSV file.
/// </summary>
public class Delimiter
{
    private Delimiter(string value) { Value = value; }
    /// <summary>
    /// Gets the string value of the delimiter.
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// Gets the comma(,) delimiter.
    /// </summary>
    public static Delimiter Comma { get { return new Delimiter(","); } }
    /// <summary>
    /// Gets the tab(\t) delimiter.
    /// </summary>
    public static Delimiter Tab { get { return new Delimiter("\t"); } }
    /// <summary>
    /// Gets the semicolon(;) delimiter.
    /// </summary>
    public static Delimiter Semicolon { get { return new Delimiter(";"); } }
    /// <summary>
    /// Gets the pipe(|) delimiter.
    /// </summary>
    public static Delimiter Pipe { get { return new Delimiter("|"); } }
}

/// <summary>
/// Newline character(s) used in the CSV file.
/// </summary>
public class NewLine
{
    private NewLine(string value) { Value = value; }
    /// <summary>
    /// Gets the string value of the newline character(s).
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// Gets the CRLF(\r\n) newline character(s).
    /// </summary>
    public static NewLine CRLF { get { return new NewLine("\r\n"); } }
    /// <summary>
    /// Gets the LF(\n) newline character(s).
    /// </summary>
    public static NewLine LF { get { return new NewLine("\n"); } }
    /// <summary>
    /// Gets the CR(\r) newline character(s).
    /// </summary>
    public static NewLine CR { get { return new NewLine("\r"); } }
}

/// <summary>
/// Write mode for the CSV file.
/// Overwrite: The existing content of the CSV file will be replaced with the new content.
/// Append: The new content will be added to the end of the existing CSV file.
/// </summary>
public enum WriteMode
{
    /// <summary>
    /// The existing content of the CSV file will be replaced with the new content.
    /// </summary>
    Overwrite,
    /// <summary>
    /// The new content will be added to the end of the existing CSV data.
    /// </summary>
    Append
}

/// <summary>
/// Handles reading from and writing to CSV files.
/// </summary>
public class CsvHandler : ICsvHandler
{
    #region Class members

    /// <summary>
    /// The name of the CSV file.
    /// </summary>
    public string File_Name { get; set; }
    /// <summary>
    /// The encoding to use when reading or writing the CSV file.
    /// </summary>
    public Encoding File_Encoding { get; set; }
    /// <summary>
    /// The delimiter used to separate values in the CSV file.
    /// </summary>
    public string Csv_Delimiter { get; set; }
    /// <summary>
    /// Indicates whether the CSV file has a header row.
    /// </summary>
    public bool Has_Header { get; set; }
    /// <summary>
    /// The list of header column names.
    /// </summary>
    public List<string> Header { get; set; }
    /// <summary>
    /// The newline character(s) used in the CSV file.
    /// </summary>
    public string New_Line { get; set; }

    #region Constants

    const string DEFAULT_ENCODING = "UTF-8";
    const string DEFAULT_DELIMITER = ",";

    /// <summary>
    /// The key used to identify the row index in the CSV data.
    /// </summary>
    public const string KEY_ROW_INDEX = "row_index,";   // I think no one will use comma in the column name

    #endregion Constants

    #endregion Class members

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the CsvHandler class with the specified parameters.
    /// </summary>
    /// <param name="file_name">The name of the CSV file.</param>
    /// <param name="encoding">The encoding to use when reading or writing the CSV file.</param>
    /// <param name="delimiter">The delimiter used to separate values in the CSV file.</param>
    /// <param name="new_line">The newline character(s) used in the CSV file.</param>
    /// <param name="has_header">Indicates whether the CSV file has a header row.</param>
    /// <param name="header">The list of header column names.</param>
    public CsvHandler(
        string file_name,
        Encoding? encoding = null,
        Delimiter? delimiter = null,
        NewLine? new_line = null,
        bool has_header = true,
        List<string>? header = null
        )
    {
        File_Name = file_name;
        File_Encoding = encoding ?? Encoding.GetEncoding(DEFAULT_ENCODING);
        Csv_Delimiter = delimiter?.Value ?? DEFAULT_DELIMITER;
        Has_Header = has_header;
        New_Line = new_line?.Value ?? NewLine.CRLF.Value;
        Header = header ?? new List<string>();
    }

    #endregion Constructor

    #region Public Methods

    /// <summary>
    /// Reads the CSV file and returns a list of rows, where each row is represented as a list of strings.
    /// </summary>
    /// <returns>A list of rows, where each row is represented as a list of strings.</returns>
    /// <param name="skip_header">Indicates whether the first row is a header and should be skipped.</param>
    /// <exception cref="CsvHandlerExceptions.InvalidCSVException"></exception>
    public List<List<string>> Read(bool skip_header = false)
    {
        List<List<string>> data_rows = new List<List<string>>();
        int row_index = 0;
        StreamReader? reader = null;

        try
        {
            reader = new StreamReader(new FileStream(File_Name, FileMode.Open, FileAccess.Read), File_Encoding);
            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                if (row_index == 0)
                {
                    SetHeader(line);

                    if (skip_header && Has_Header)
                    {
                        // Skip the header row if specified
                        row_index++;
                        continue;
                    }
                }

                data_rows.Add(InspectLine(line, ref reader, ref row_index));
                row_index++;
            }
            return data_rows;
        }
        catch (CsvHandlerExceptions.InvalidCSVException ex)
        {
            throw new CsvHandlerExceptions.InvalidCSVException($"Error reading CSV file at row {row_index}: {ex.Message}");
        }
        finally
        {
            reader?.Dispose();
        }
    }

    /// <summary>
    /// Reads the CSV file and returns its contents as a dictionary, where the keys are the header columns and the values are the corresponding row values.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="CsvHandlerExceptions.InvalidArgumentException"></exception>
    /// <exception cref="CsvHandlerExceptions.InvalidCSVException"></exception>
    public List<Dictionary<string, string>> ReadAsDictionaryList()
    {
        // TODO: Consider adding row index will be optional in the dictionary output, controlled by a parameter.

        List<Dictionary<string, string>> result = new List<Dictionary<string, string>>();
        List<List<string>> data_rows = Read(true);
        int header_count = Header.Count;

        if (header_count == 0)
        {
            throw new CsvHandlerExceptions.InvalidArgumentException("Header is empty. Cannot read CSV as dictionary.");
        }

        bool row_index_useable = !Header.Contains(KEY_ROW_INDEX);   // Check if the row index key is not already present in the header

        for (int i = 0; i < data_rows.Count; i++)
        {
            List<string> row = data_rows[i];
            if (row.Count != header_count)
            {
                throw new CsvHandlerExceptions.InvalidCSVException($"Row has a different number of columns ({row.Count}) than the header ({header_count}).");
            }

            Dictionary<string, string> row_dict = new Dictionary<string, string>();

            if (row_index_useable)
                row_dict[KEY_ROW_INDEX] = (i + 1).ToString(); // Add the row index to the dictionary if usable

            for (int j = 0; j < header_count; j++)
            {
                row_dict[Header[j]] = row[j];
            }
            result.Add(row_dict);
        }

        return result;
    }

    /// <summary>
    /// Writes the provided data rows to the CSV file, either overwriting or appending based on the specified file mode.
    /// </summary>
    /// <param name="data_rows">The list of rows to write to the CSV file.</param>
    /// <param name="new_line">The newline character to use.</param>
    /// <param name="write_mode">The mode to use when writing to the CSV file, either overwrite or append.</param>
    /// <param name="write_header">Indicates whether to write the header row to the CSV file. Defaults to true.</param>
    /// <param name="force_double_quotes">Indicates whether to force double quotes around each field in the CSV file. Defaults to false.</param>
    /// <exception cref="CsvHandlerExceptions">Thrown when an error occurs while writing to the CSV file.</exception>
    public void Write(List<List<string>> data_rows, NewLine? new_line = null, WriteMode write_mode = WriteMode.Overwrite, bool write_header = true, bool force_double_quotes = false)
    {
        // TODO: Why not accept List<List<object>> for more flexibility?

        StreamWriter? writer = null;

        try
        {
            if (write_mode == WriteMode.Overwrite)
            {
                if (File.Exists(File_Name)) // Delete the file if it exists to overwrite it
                    File.Delete(File_Name);

                writer = new StreamWriter(new FileStream(File_Name, FileMode.Create, FileAccess.Write), File_Encoding);
            }
            else if (write_mode == WriteMode.Append)
            {
                writer = new StreamWriter(new FileStream(File_Name, FileMode.Append, FileAccess.Write), File_Encoding);
            }
            else
            {
                throw new CsvHandlerExceptions.InvalidArgumentException("Invalid write mode");
            }

            // Set the newline character if provided
            string newline_character = new_line?.Value ?? New_Line;
            writer.NewLine = newline_character;

            if (write_header)
            {
                if (Header.Count == 0)
                {
                    throw new CsvHandlerExceptions.InvalidArgumentException("Header is empty. Cannot write header to CSV file.");
                }
                else
                {
                    writer.WriteLine(JoinRow(Header, force_double_quotes));
                }
            }

            foreach (List<string> row in data_rows)
            {
                // Join the row elements with the specified delimiter and write to the file
                writer.WriteLine(JoinRow(row, force_double_quotes));
            }
        }
        finally
        {
            writer?.Close();
        }
    }

    /// <summary>
    /// Writes the provided data rows to the CSV file, where each row is represented as a list of objects.
    /// </summary>
    /// <param name="data_rows">The list of rows to write to the CSV file, where each row is represented as a list of objects.</param>
    /// <param name="new_line">The newline character to use for writing the rows. If null, the default newline character is used.</param>
    /// <param name="write_mode">The mode in which to write to the file (Overwrite or Append).</param>
    /// <param name="write_header">Whether to write the header row to the file.</param>
    /// <param name="force_double_quotes">Whether to force double quotes around all values.</param>
    /// <remarks>
    /// This method converts all objects in the provided data rows to their string representations before writing them to the CSV file.
    /// </remarks>
    public void Write(List<List<object>> data_rows, NewLine? new_line = null, WriteMode write_mode = WriteMode.Overwrite, bool write_header = true, bool force_double_quotes = false)
    {
        List<List<string>> string_data_rows = data_rows.Select(row => row.Select(obj => obj?.ToString() ?? string.Empty).ToList()).ToList();
        Write(string_data_rows, new_line, write_mode, write_header, force_double_quotes);
    }

    #endregion Public Methods

    #region Private Helper Methods

    private List<string>? SetHeader(string row)
    {
        if (!Has_Header) return null;
        else if (string.IsNullOrWhiteSpace(row))
            throw new CsvHandlerExceptions.InvalidArgumentException("Header row cannot be null or empty.");

        Header = SplitLine(row);

        if (IsDuplicated(Header))
        {
            HashSet<string> seen = new HashSet<string>();
            foreach (string header in Header)
            {
                if (!seen.Add(header))
                {
                    throw new CsvHandlerExceptions.InvalidArgumentException("Duplicate header found: " + header);
                }
            }
        }

        return Header;
    }

    private List<string> InspectLine(string line, ref StreamReader reader, ref int row_index)
    {
        //List<string> split_line_result = SplitLine(line);
        List<string> split_line_result = new List<string>();

        while (RowContainsNewline(line, ref split_line_result))
        {
            string? next_line = reader.ReadLine() ?? throw new CsvHandlerExceptions.InvalidCSVException("Unexpected end of file while reading a multiline row.");
            line += New_Line + next_line;
            row_index++;
        }

        return split_line_result;
    }

    /// <summary>
    /// Checks if the last element of the split line contains a newline character, indicating that the row is not complete.
    /// </summary>
    /// <param name="current_row"></param>
    /// <param name="split_line_result"></param>
    /// <returns>True if the last element contains a newline character, false otherwise.</returns>
    private bool RowContainsNewline(string current_row, ref List<string> split_line_result)
    {
        split_line_result = SplitLine(current_row);

        if (split_line_result.Count == 0)
        {
            return false;
        }

        string last_element = split_line_result[split_line_result.Count - 1];
        if (last_element.EndsWith('\n') || last_element.EndsWith('\r'))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Splits a line of text into a list of strings based on the specified delimiter.
    /// </summary>
    /// <param name="line">The line of text to split.</param>
    /// <returns>A list of strings representing the split line.</returns>
    /// <exception cref="CsvHandlerExceptions.InvalidCSVException">Thrown when the line cannot be split correctly.</exception>
    private List<string> SplitLine(string line)
    {
        List<string> result_list = new List<string>();
        StringBuilder current_value = new StringBuilder();
        bool inside_quotes = false;
        int index = 0;

        foreach (char c in line)
        {
            if (c == '"')
            {
                if (!inside_quotes && index > 0 && line[index - 1] == '"')
                {
                    // Escaped quote, add it to the current value
                    current_value.Append(c);
                }

                // Toggle the inside_quotes flag when encountering a quote character
                inside_quotes = !inside_quotes;
            }
            else if (c.ToString() == Csv_Delimiter && !inside_quotes)
            {
                // Delimiter found, add the current value to the result list and reset current_value
                result_list.Add(current_value.ToString());
                current_value.Clear();
            }
            else if (c == '\n' || c == '\r')
            {
                // Newline character
                if (inside_quotes)
                    current_value.Append(c); // Inside quotes, treat as part of the value
                else
                    break; // Outside quotes, treat as end of line
            }
            else
            {
                // Regular character, add it to the current value
                current_value.Append(c);
            }
            index++;
        }

        if (inside_quotes)
            current_value.Append(New_Line); // If still inside quotes, add a newline to the current value

        // Add the last value to the result list
        result_list.Add(current_value.ToString());
        return result_list;
    }

    private bool IsDuplicated(List<string> row_elements)
    {
        HashSet<string> seen_items = [];
        return row_elements.Any(x => !seen_items.Add(x));
    }

    /// <summary>
    /// Joins a list of strings into a single string using the specified delimiter, handling quotes and escaping as necessary.
    /// </summary>
    /// <param name="row">The list of strings representing a row in the CSV file.</param>
    /// <param name="force_double_quotes">Indicates whether to force double quotes around each field in the CSV file. Defaults to false.</param>
    /// <returns>A single string representing the joined row.</returns>
    private string JoinRow(List<string> row, bool force_double_quotes)
    {
        StringBuilder joined_row = new StringBuilder();
        for (int i = 0; i < row.Count; i++)
        {
            string value = row[i];
            // If the value contains the delimiter, newline, or an odd number of quotes, wrap it in quotes and escape any existing quotes
            if (force_double_quotes || value.Contains(Csv_Delimiter) || value.Contains('\n') || value.Contains('\r') || value.Count(c => c == '"') % 2 != 0)
            {
                // Escape quotes in the value
                if (value.Contains('"'))
                {
                    value = value.Replace("\"", "\"\"");
                }
                value = $"\"{value}\"";
            }
            joined_row.Append(value);
            if (i < row.Count - 1)
            {
                joined_row.Append(Csv_Delimiter);
            }
        }
        return joined_row.ToString();
    }

    #endregion Private Helpter Methods
}

#region ICsvHandler Interface

/// <summary>
/// Interface for CSV file handling operations.
/// </summary>
public interface ICsvHandler
{
    /// <summary>
    /// Key for the row index in the CSV file.
    /// </summary>
    const string KEY_ROW_INDEX = "row_index";

    /// <summary>
    /// Gets or sets the file name for the CSV file.
    /// </summary>
    string File_Name { get; set; }

    /// <summary>
    /// Gets or sets the encoding used for reading and writing the CSV file.
    /// </summary>
    Encoding File_Encoding { get; set; }

    /// <summary>
    /// Gets or sets the delimiter used to separate values in the CSV file.
    /// </summary>
    string Csv_Delimiter { get; set; }

    /// <summary>
    /// Gets or sets the flag for whether the file has a header line or not
    /// </summary>
    bool Has_Header { get; set; }

    /// <summary>
    /// Gets or sets the CSV header as a string list
    /// </summary>
    List<string> Header { get; set; }

    /// <summary>
    /// Gets or sets the newline character used in the CSV file.
    /// </summary>
    string New_Line { get; set; }

    /// <summary>
    /// Reads the CSV file and returns a list of rows, where each row is represented as a list of strings.
    /// </summary>
    /// <param name="skip_header">Indicates whether the first row is a header and should be skipped.</param>
    /// <returns>A list of rows, where each row is represented as a list of strings.</returns>
    /// <exception cref="CsvHandlerExceptions.InvalidCSVException"></exception>
    /// <exception cref="CsvHandlerExceptions.InvalidArgumentException"></exception>
    List<List<string>> Read(bool skip_header = false);

    /// <summary>
    /// Reads the CSV file and returns its contents as a dictionary, where the keys are the header columns and the values are the corresponding row values.
    /// </summary>
    /// <returns>A list of dictionaries, where each dictionary represents a row with header columns as keys.</returns>
    /// <exception cref="CsvHandlerExceptions.InvalidArgumentException"></exception>
    /// <exception cref="CsvHandlerExceptions.InvalidCSVException"></exception>
    List<Dictionary<string, string>> ReadAsDictionaryList();

    /// <summary>
    /// Writes the provided data rows to the CSV file, either overwriting or appending based on the specified file mode.
    /// </summary>
    /// <param name="data_rows">The list of rows to write to the CSV file, where each row is represented as a list of strings.</param>
    /// <param name="new_line">The newline character to use.</param>
    /// <param name="write_mode">The write mode, either overwrite or append.</param>
    /// <param name="write_header">Indicates whether to write the header row.</param>
    /// <param name="force_double_quotes">Indicates whether to force double quotes around all values.</param>
    /// <exception cref="CsvHandlerExceptions">Thrown when an error occurs while writing to the CSV file.</exception>
    void Write(List<List<string>> data_rows, NewLine? new_line = null, WriteMode write_mode = WriteMode.Overwrite, bool write_header = true, bool force_double_quotes = false);

    /// <summary>
    /// Writes the provided data rows to the CSV file, where each row is represented as a list of objects.
    /// </summary>
    /// <param name="data_rows">The list of rows to write to the CSV file, where each row is represented as a list of objects.</param>
    /// <param name="new_line">The newline character to use for writing the rows. If null, the default newline character is used.</param>
    /// <param name="write_mode">The mode in which to write to the file (Overwrite or Append).</param>
    /// <param name="write_header">Whether to write the header row to the file.</param>
    /// <param name="force_double_quotes">Whether to force double quotes around all values.</param>
    /// <remarks>
    /// This method converts all objects in the provided data rows to their string representations before writing them to the CSV file.
    /// </remarks>
    /// <exception cref="CsvHandlerExceptions">Thrown when an error occurs while writing to the CSV file.</exception>
    void Write(List<List<object>> data_rows, NewLine? new_line = null, WriteMode write_mode = WriteMode.Overwrite, bool write_header = true, bool force_double_quotes = false);
}

#endregion ICsvHandler Interface