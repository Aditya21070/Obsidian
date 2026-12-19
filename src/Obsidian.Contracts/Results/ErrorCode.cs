namespace Obsidian.Contracts.Results;

/// <summary>
/// Represents a strongly-typed error code.
/// </summary>
/// <param name="Value">The raw code value (e.g. <c>OBS-APP-NFD-001</c>).</param>
public readonly record struct ErrorCode(string Value)
{
    #region Public API

    /// <summary>
    /// Gets a value indicating whether the code has a non-empty value.
    /// </summary>
    public bool HasValue => !string.IsNullOrWhiteSpace(Value);

    /// <summary>
    /// Returns the code string value.
    /// </summary>
    /// <returns>The error code value.</returns>
    public override string ToString() => Value ?? string.Empty;

    #endregion
}
