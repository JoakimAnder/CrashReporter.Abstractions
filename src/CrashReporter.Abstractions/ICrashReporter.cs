
namespace CrashReporter.Abstractions;

public interface ICrashReporter
{
    Task Initialize(CancellationToken cancellationToken);
    Task<ICrash?> GetReport(CancellationToken cancellationToken);
}
