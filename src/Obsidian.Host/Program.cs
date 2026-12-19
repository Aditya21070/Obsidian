namespace Obsidian.Host;

/// <summary>
/// Monolith desktop host entry point (Obsidian development project).
/// PhotinoX.Blazor bootstrap will be added in Milestone 7.
/// </summary>
internal static class Program
{
    #region Public API

    /// <summary>
    /// Starts the Monolith host.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    public static void Main(string[] args)
    {
        Console.WriteLine("Monolith (codename: Obsidian) - host scaffold initialized.");
        Console.WriteLine("PhotinoX.Blazor bootstrap will be added in Milestone 7.");
    }

    #endregion
}
