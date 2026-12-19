using Obsidian.Contracts.Primitives;

namespace Obsidian.Contracts.Games;

/// <summary>
/// Represents immutable plugin metadata loaded from a manifest.
/// </summary>
/// <param name="Id">The stable game identifier.</param>
/// <param name="Name">The display name.</param>
/// <param name="Version">The plugin version.</param>
/// <param name="Author">The plugin author.</param>
/// <param name="Description">The plugin description.</param>
/// <param name="MinCoreVersion">The minimum supported core version.</param>
/// <param name="EntryAssembly">The plugin assembly file name.</param>
/// <param name="EntryType">The Blazor entry component type name.</param>
/// <param name="Icon">An optional icon path/name.</param>
public sealed record GameManifest(
    GameId Id,
    GameName Name,
    PluginVersion Version,
    string Author,
    string Description,
    PluginVersion MinCoreVersion,
    string EntryAssembly,
    string EntryType,
    string? Icon = null);
