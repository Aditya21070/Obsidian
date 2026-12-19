using Obsidian.Contracts.Results;

namespace Obsidian.Contracts.Primitives;

/// <summary>
/// Represents a semantic version value used by plugins and the core app.
/// </summary>
/// <param name="Value">The normalized version string.</param>
public readonly record struct PluginVersion(string Value)
{
    #region Public API

    /// <summary>
    /// Creates a validated semantic version.
    /// </summary>
    /// <param name="value">The raw version string.</param>
    /// <returns>A success result containing the version; otherwise a failure.</returns>
    public static Result<PluginVersion> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<PluginVersion>.Failure(new Error(
                new ErrorCode("OBS-CON-VAL-005"),
                "Version is required.",
                ErrorLayer.Contracts,
                ErrorSeverity.Error,
                nameof(PluginVersion)));
        }

        string normalized = value.Trim();
        bool isValid = Version.TryParse(normalized, out _);
        if (!isValid)
        {
            return Result<PluginVersion>.Failure(new Error(
                new ErrorCode("OBS-CON-VAL-006"),
                "Version must be a valid semantic version (e.g. 1.0.0).",
                ErrorLayer.Contracts,
                ErrorSeverity.Error,
                nameof(PluginVersion)));
        }

        return Result<PluginVersion>.Success(new PluginVersion(normalized));
    }

    /// <summary>
    /// Converts the version to a <see cref="Version"/> instance.
    /// </summary>
    /// <returns>The parsed version.</returns>
    public Version ToVersion() => Version.Parse(Value);

    /// <summary>
    /// Returns the version string.
    /// </summary>
    /// <returns>The version string.</returns>
    public override string ToString() => Value;

    #endregion
}
