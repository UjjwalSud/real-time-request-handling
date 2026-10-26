using RequestProcessing.Application.Common.Interfaces;

namespace RequestProcessing.Infrastructure.Common.Services;

public class ExceptionDetailService : IExceptionDetailService
{
    public ExceptionDetails Build(Exception exception)
    {
        var details = new ExceptionDetails
        {
            ExceptionType = exception.GetType().FullName,
            Message = exception.Message.Trim(),
            Source = exception.TargetSite?.DeclaringType?.FullName ?? exception.Source,
            StackTrace = exception.StackTrace
        };

        var inner = exception.InnerException;
        while (inner is not null)
        {
            details.InnerExceptions.Add($"{inner.GetType().FullName}: {inner.Message.Trim()}");
            inner = inner.InnerException;
        }

        return details;
    }
}
