
namespace CrashReporter.Abstractions;

public interface ICrashReportSource
{
    /// <summary>
    /// Consumes the pending crash report from this source, if one exists.
    /// </summary>
    /// <remarks>
    /// This is a one-shot, destructive read: the returned report is removed from the source,
    /// so a subsequent call returns <see langword="null"/> until a new crash occurs.
    /// </remarks>
    /// <param name="cancellationToken"></param>
    /// <returns>The pending crash report, or <see langword="null"/> if none is available.</returns>
    Task<ICrash?> Consume(CancellationToken cancellationToken);
}
