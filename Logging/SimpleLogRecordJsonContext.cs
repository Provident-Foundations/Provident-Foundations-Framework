using System.Text.Json.Serialization;

namespace Provident.Foundations.Logging;

[JsonSerializable(typeof(SimpleLogRecord))]
internal partial class SimpleLogRecordJsonContext : JsonSerializerContext
{
}
