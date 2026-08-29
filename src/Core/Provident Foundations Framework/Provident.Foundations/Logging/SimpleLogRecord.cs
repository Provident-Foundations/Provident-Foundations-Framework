using Provident.Foundations.Abstractions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Provident.Foundations.Logging;

/// <summary>
/// Provides an implementaton for a simple log record.
/// </summary>
public record SimpleLogRecord : StructuredLogRecordBase
{
    /// <summary>
    /// Shared serializer options for log record JSON operations.
    /// </summary>
    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        WriteIndented = true,
        IndentSize = 4
    };

    // Source-generated context instance using your options.
    // This is only needed for trimming purposes.
    private static readonly SimpleLogRecordJsonContext _jsonContext = new(_serializerOptions);


    /// <summary>
    /// Creates a new instance of the <see cref="SimpleLogRecord"/> class.
    /// </summary>
    /// <param name="jsonText">
    /// A string containing the text representation of a log record in JSON format.
    /// </param>
    /// <returns>
    /// The deserialized <see cref="SimpleLogRecord"/> instance, or null if the input is null or whitespace, or if deserialization fails.
    /// </returns>
    public static SimpleLogRecord? FromJson(string jsonText)
    {
        SimpleLogRecord? record = null;

        try
        {
            record = JsonSerializer.Deserialize(jsonText, _jsonContext.SimpleLogRecord);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"Deserialization of a log record failed: {ex}");
        }

        return record;
    }

    /// <summary>
    /// Converts the current log record to a JSON string representation.
    /// </summary>
    /// <returns>
    /// A string containing the JSON representation of the log record, or null if the conversion fails.
    /// </returns>
    public string? ToJson()
    {
        string? logData = null;

        try
        {
            logData = JsonSerializer.Serialize(this, _jsonContext.SimpleLogRecord);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"Serialization of a log record failed: {ex}");
        }
        return logData;
    }
}

[JsonSerializable(typeof(SimpleLogRecord))]
internal partial class SimpleLogRecordJsonContext : JsonSerializerContext { }