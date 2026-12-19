namespace Obsidian.Contracts.Games;

/// <summary>
/// Defines the entry point for a Monolith game plugin.
/// </summary>
public interface IGameModule
{
    #region Properties

    /// <summary>
    /// Gets the plugin manifest.
    /// </summary>
    GameManifest Manifest { get; }

    /// <summary>
    /// Gets the Blazor component type used as the game's entry point.
    /// </summary>
    Type EntryComponent { get; }

    /// <summary>
    /// Gets optional default settings for the game.
    /// </summary>
    IReadOnlyDictionary<string, string> DefaultSettings { get; }

    #endregion
}
