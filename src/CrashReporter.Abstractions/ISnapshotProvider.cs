
namespace CrashReporter.Abstractions;

/// <summary>
/// Creates snapshots representing the current state for crash reporting.
/// </summary>
public interface ISnapshotProvider
{
    /// <summary>
    /// Generates a snapshot. Called while handling a crash, so implementations should be fast and avoid throwing.
    /// </summary>
    /// <returns>A Snapshot instance representing current state.</returns>
    ValueTask<Snapshot> TakeSnapshot(CancellationToken cancellationToken);
}
