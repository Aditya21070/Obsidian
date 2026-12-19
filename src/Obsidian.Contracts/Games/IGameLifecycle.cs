using Obsidian.Contracts.Results;

namespace Obsidian.Contracts.Games;

/// <summary>
/// Defines optional lifecycle hooks for a game plugin.
/// </summary>
public interface IGameLifecycle
{
    #region Public API

    /// <summary>
    /// Initializes the game with the provided context.
    /// </summary>
    /// <param name="context">The game context.</param>
    /// <returns>A result indicating success or failure.</returns>
    Result Initialize(IGameContext context);

    /// <summary>
    /// Starts the game.
    /// </summary>
    /// <returns>A result indicating success or failure.</returns>
    Result Start();

    /// <summary>
    /// Pauses the game.
    /// </summary>
    /// <returns>A result indicating success or failure.</returns>
    Result Pause();

    /// <summary>
    /// Resumes the game.
    /// </summary>
    /// <returns>A result indicating success or failure.</returns>
    Result Resume();

    /// <summary>
    /// Stops the game.
    /// </summary>
    /// <returns>A result indicating success or failure.</returns>
    Result Stop();

    #endregion
}
