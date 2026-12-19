using System.Text.RegularExpressions;
using Obsidian.Contracts.Results;

namespace Obsidian.Contracts.Primitives;

/// <summary>
/// Represents a validated, stable game/plugin identifier.
/// </summary>
/// <param name="Value">The identifier value.</param>
public readonly partial record struct GameId(string Value)
{
    #region Public API

    /// <summary>
    /// Creates a validated <see cref="GameId"/>.
    /// </summary>
    /// <param name="value">The raw value.</param>
    /// <returns>A success result containing the game id; otherwise a failure.</returns>
    public static Result<GameId> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<GameId>.Failure(new Error(
                new ErrorCode("OBS-CON-VAL-001"),
                "Game id is required.",
                ErrorLayer.Contracts,
                ErrorSeverity.Error,
                nameof(GameId)));
        }

        string normalized = value.Trim().ToLowerInvariant();
        if (!IdPattern().IsMatch(normalized))
        {
            return Result<GameId>.Failure(new Error(
                new ErrorCode("OBS-CON-VAL-002"),
                "Game id must contain only lowercase letters, numbers, and hyphens.",
                ErrorLayer.Contracts,
                ErrorSeverity.Error,
                nameof(GameId)));
        }

        return Result<GameId>.Success(new GameId(normalized));
    }

    /// <summary>
    /// Returns the identifier value.
    /// </summary>
    /// <returns>The identifier value.</returns>
    public override string ToString() => Value;

    #endregion

    #region Private Helpers

    [GeneratedRegex("^[a-z0-9-]{2,64}$", RegexOptions.CultureInvariant)]
    private static partial Regex IdPattern();

    #endregion
}
