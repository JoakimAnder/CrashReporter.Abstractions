
namespace CrashReporter.Abstractions;

/// <summary>
/// A named bag of contextual data captured at crash time.
/// </summary>
/// <param name="Name">Identifies the source of the snapshot (for example "device", "app", or a custom provider's key).</param>
/// <param name="CapturedData">Flat key/value pairs describing the captured state.</param>
public sealed record Snapshot(string Name, IReadOnlyDictionary<string, string> CapturedData);