namespace Obsidian.Contracts.Results;

/// <summary>
/// Identifies the architectural layer where an error originated.
/// </summary>
public enum ErrorLayer
{
    /// <summary>Contract/ABI layer.</summary>
    Contracts = 0,

    /// <summary>Domain layer.</summary>
    Domain = 1,

    /// <summary>Application layer.</summary>
    Application = 2,

    /// <summary>Infrastructure layer.</summary>
    Infrastructure = 3,

    /// <summary>Presentation/UI layer.</summary>
    Presentation = 4,

    /// <summary>Host/composition layer.</summary>
    Host = 5,

    /// <summary>Plugin/game module layer.</summary>
    Plugin = 6
}
