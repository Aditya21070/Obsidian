using Obsidian.Contracts.Results;

namespace Obsidian.Contracts.Primitives;

/// <summary>
/// Represents a validated game display name.
/// </summary>
/// <param name="Value">The display name value.</param>
public readonly record struct GameName(string Value)
{
    #region Public API

    /// <summary>
    /// Creates a validated <see cref="GameName"/>.
    /// </summary>
    /// <param name="value">The raw value.</param>
    /// <returns>A success result containing the game name; otherwise a failure.</returns>
    public static Result<GameName> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<GameName>.Failure(new Error(
                new ErrorCode("OBS-CON-VAL-003"),
                "Game name is required.",
                ErrorLayer.Contracts,
                ErrorSeverity.Error,
                nameof(GameName)));
        }

        string normalized = value.Trim();
        if (normalized.Length > 80)
        {
            return Result<GameName>.Failure(new Error(
                new ErrorCode("OBS-CON-VAL-004"),
                "Game name must be 80 characters or fewer.",
                ErrorLayer.Contracts,
                ErrorSeverity.Error,
                nameof(GameName)));
        }

        return Result<GameName>.Success(new GameName(normalized));
    }

    /// <summary>
    /// Returns the display name.
    /// </summary>
    /// <returns>The display name.</returns>
    public override string ToString() => Value;

    #endregion
}
