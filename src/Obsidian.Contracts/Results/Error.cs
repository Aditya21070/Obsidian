using Obsidian.Contracts.Diagnostics;

namespace Obsidian.Contracts.Results;

/// <summary>
/// Represents a structured, immutable error value.
/// </summary>
/// <param name="Code">The stable error code.</param>
/// <param name="Message">A safe, human-readable message.</param>
/// <param name="Layer">The layer where the error originated.</param>
/// <param name="Severity">The error severity.</param>
/// <param name="Target">An optional target (field, plugin id, path key, etc.).</param>
/// <param name="CorrelationId">An optional correlation identifier.</param>
/// <param name="Details">Optional structured diagnostic details.</param>
public sealed record Error(
    ErrorCode Code,
    string Message,
    ErrorLayer Layer,
    ErrorSeverity Severity = ErrorSeverity.Error,
    string? Target = null,
    CorrelationId? CorrelationId = null,
    IReadOnlyDictionary<string, string>? Details = null)
{
    #region Public API

    /// <summary>
    /// Creates a new error with the provided correlation identifier.
    /// </summary>
    /// <param name="correlationId">The correlation identifier.</param>
    /// <returns>A copy of the error containing the correlation identifier.</returns>
    public Error WithCorrelationId(CorrelationId correlationId) =>
        this with { CorrelationId = correlationId };

    /// <summary>
    /// Creates a new error with an additional detail entry.
    /// </summary>
    /// <param name="key">The detail key.</param>
    /// <param name="value">The detail value.</param>
    /// <returns>A copy of the error containing the detail.</returns>
    public Error WithDetail(string key, string value)
    {
        Dictionary<string, string> details = Details is null
            ? new Dictionary<string, string>(StringComparer.Ordinal)
            : new Dictionary<string, string>(Details, StringComparer.Ordinal);

        details[key] = value;
        return this with { Details = details };
    }

    #endregion
}
