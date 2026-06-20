
namespace CrashReporter.Abstractions;

public interface ICrashReportProvider
{
    /// <summary>
    /// Get a crash report, if any exist.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ICrash?> GetReport(CancellationToken cancellationToken);
}
