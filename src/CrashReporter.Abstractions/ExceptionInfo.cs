
namespace CrashReporter.Abstractions;

public sealed record ExceptionInfo(
    string Type,
    string Message,
    string? StackTrace,
    ExceptionInfo? InnerException,
    IReadOnlyCollection<ExceptionInfo>? InnerExceptions  // for AggregateException
)
{
    [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(ex))]
    public static ExceptionInfo? FromException(Exception? ex)
    {
        if (ex is null)
            return null;

        ExceptionInfo exceptionInfo = new(
            Type: ex.GetType().FullName ?? ex.GetType().Name,
            Message: ex.Message,
            StackTrace: ex.StackTrace,
            InnerException: ex.InnerException is not null ? FromException(ex.InnerException) : null,
            InnerExceptions: ex is AggregateException agg ? agg.InnerExceptions.Select(FromException).OfType<ExceptionInfo>().ToArray() : null
        );

        return exceptionInfo;
    }

    public static implicit operator ExceptionInfo(Exception ex) => FromException(ex);
}