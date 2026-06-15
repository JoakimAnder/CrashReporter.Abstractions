
namespace CrashReporter.Abstractions;

public interface ICrash
{
    Guid Id { get; }
    string Type { get; }
    string Raw { get; }
    DateTime TimeStampUTC { get; }
    ExceptionInfo? ExceptionInfo { get; }
    IReadOnlyCollection<Snapshot> Snapshots { get; }
}