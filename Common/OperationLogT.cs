using Microsoft.Extensions.Logging.Abstractions;

namespace Provident.Foundations.Common
{
    /// <summary>
    /// Provides a more comprehensive result variable with logging capability for complex processes.
    /// </summary>
    public class OperationLog : OperationResult
    {
        /// <summary>
        /// 
        /// </summary>
        public OperationLogEntryCollection Entries { get; } = [];

        /// <summary>
        /// Adds a failure message to the log.
        /// </summary>
        /// <param name="message">
        /// A string containing the text of the failure message.
        /// </param>
        public void AddFailure(string message)
        {
            Entries.Add(new OperationLogEntry
            {
                Level = Microsoft.Extensions.Logging.LogLevel.Error,
                Message = message
            });
        }
        
        /// <summary>
        /// Adds a failure message to the log.
        /// </summary>
        /// <param name="message">
        /// A string containing the text of the failure message.
        /// </param>
        /// <param name="file">
        /// A string containing the name of the file.
        /// </param>
        public void AddFailure(string message, string file)
        {
            Entries.Add(new OperationLogEntry
            {
                Level = Microsoft.Extensions.Logging.LogLevel.Error,
                Message = message,
                File = file

            });
        }

        /// <summary>
        /// Adds a failure message to the log with a related source line number.
        /// </summary>
        /// <param name="message">
        /// A string containing the text of the failure message.
        /// </param>
        /// <param name="file">
        /// A string containing the name of the file.
        /// </param>
        /// <param name="lineNumber">
        /// An integer specifying the line number in the related file.
        /// </param>
        public void AddFailure(string message, string file, int? lineNumber)
        {
            Entries.Add(new OperationLogEntry
            {
                Level = Microsoft.Extensions.Logging.LogLevel.Error,
                Message = message,
                File = file,
                LineNumber = lineNumber
            });
        }

        /// <summary>
        /// Adds an informational message to the log.
        /// </summary>
        /// <param name="message">
        /// A string containing the text of the message.
        /// </param>
        public void AddInfo(string message)
        {
            Entries.Add(new OperationLogEntry
            {
                Level = Microsoft.Extensions.Logging.LogLevel.Information,
                Message = message
            });
        }

        /// <summary>
        /// Adds a failure message to the log.
        /// </summary>
        /// <param name="result">
        /// The <see cref="OperationResult"/> containing the failure details.
        /// </param>
        public void AddFailure(OperationResult result)
        {
            var entry = new OperationLogEntry
            {
                Level = Microsoft.Extensions.Logging.LogLevel.Error,
                Message = result.Message,
            };
            if (result.Exceptions is not null && result.Exceptions.Count > 0)
            {
                entry.Exceptions.AddRange(result.Exceptions);
            }
            Entries.Add(entry);

        }
    }
}
