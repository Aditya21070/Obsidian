namespace Obsidian.Contracts.Results;

/// <summary>
/// Represents the severity of an error.
/// </summary>
public enum ErrorSeverity
{
    /// <summary>Informational diagnostic.</summary>
    Info = 0,

    /// <summary>Recoverable issue.</summary>
    Warning = 1,

    /// <summary>Operation failed.</summary>
    Error = 2,

    /// <summary>Critical/fatal failure.</summary>
    Fatal = 3
}
