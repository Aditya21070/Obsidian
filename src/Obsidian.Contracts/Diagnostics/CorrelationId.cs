namespace Obsidian.Contracts.Diagnostics;

/// <summary>
/// Represents a correlation identifier used to trace an operation across layers.
/// </summary>
public readonly record struct CorrelationId
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="CorrelationId"/> struct.
    /// </summary>
    /// <param name="value">The underlying correlation value.</param>
    public CorrelationId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Correlation id cannot be null or whitespace.", nameof(value));
        }

        Value = value;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the raw correlation value.
    /// </summary>
    public string Value { get; }

    #endregion

    #region Public API

    /// <summary>
    /// Creates a new correlation identifier.
    /// </summary>
    /// <returns>A new <see cref="CorrelationId"/>.</returns>
    public static CorrelationId New() => new(Guid.NewGuid().ToString("N"));

    /// <summary>
    /// Returns the string representation of the correlation identifier.
    /// </summary>
    /// <returns>The correlation identifier value.</returns>
    public override string ToString() => Value;

    #endregion
}
