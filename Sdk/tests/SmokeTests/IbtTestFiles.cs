namespace SmokeTests;

/// <summary>The IBT files the smoke tests replay.</summary>
/// <remarks>
/// One file, in the repository's root <c>data</c> folder, shared by every test project and fetched by CI.
/// </remarks>
internal static class IbtTestFiles
{
    public static readonly string Shared =
        Path.Combine(AppContext.BaseDirectory, "data", "roadatlanta_2025.ibt");

    /// <summary>Every file the per-file theories run against.</summary>
    public static IReadOnlyList<string> All { get; } = [Shared];
}
