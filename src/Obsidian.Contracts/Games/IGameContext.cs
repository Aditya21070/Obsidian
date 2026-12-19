using Obsidian.Contracts.Diagnostics;

namespace Obsidian.Contracts.Games;

/// <summary>
/// Provides a narrow, safe context to game plugins.
/// </summary>
public interface IGameContext
{
    #region Properties

    /// <summary>
    /// Gets the current correlation identifier.
    /// </summary>
    CorrelationId CorrelationId { get; }

    /// <summary>
    /// Gets a plugin logger.
    /// </summary>
    IPluginLogger Logger { get; }

    #endregion
}

/// <summary>
/// Defines a minimal logging abstraction for plugins (no external logging dependency).
/// </summary>
public interface IPluginLogger
{
    #region Public API

    /// <summary>
    /// Logs an informational message.
    /// </summary>
    /// <param name="message">The message.</param>
    void Info(string message);

    /// <summary>
    /// Logs a warning message.
    /// </summary>
    /// <param name="message">The message.</param>
    void Warn(string message);

    /// <summary>
    /// Logs an error message.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="exception">An optional exception.</param>
    void Error(string message, Exception? exception = null);

    #endregion
}
