using Microsoft.Extensions.Logging;
using Provident.Foundations.Abstractions;
using Provident.Foundations.Collections;

namespace Provident.Foundations.Common
{
    /// <summary>
    /// Represents a single entry in the operation log.
    /// </summary>
    public class OperationLogEntry : DisposableObjectBase
    {
        /// <summary>
        /// Cleans up any resources used by the object.
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            Exceptions?.Clear();
            Message = null;
            File = null;
            base.Dispose(disposing);
        }

        /// <summary>
        /// Gets or sets the date and time the item was created.
        /// </summary>
        public DateTime LogDateTime { get; } = DateTime.Now;

        /// <summary>
        /// Gets or sets the level of the logging item.
        /// </summary>
        public LogLevel Level { get; set; }

        /// <summary>
        /// Gets or sets the name of the related file.
        /// </summary>
        public string? File { get; set; }

        /// <summary>
        /// Gets or sets the line number in the related file.
        /// </summary>
        public int? LineNumber { get; set; }

        /// <summary>
        /// Gets or ets the text message to store for the log item.
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// Gets or sets the description or name of a parent context.
        /// </summary>
        public string? ParentReference { get; set; }

        /// <summary>
        /// Gets the reference to the list of exceptions.
        /// </summary>
        public ExceptionCollection Exceptions { get; } = [];
    }
}
