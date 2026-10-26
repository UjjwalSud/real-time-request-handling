namespace RequestProcessing.Application.Common.Interfaces;

public class ExceptionDetails
{
    public string? ExceptionType { get; set; }
    public string? Message { get; set; }
    public string? Source { get; set; }
    public string? StackTrace { get; set; }
    public List<string> InnerExceptions { get; set; } = new();
}

public interface IExceptionDetailService : ITransientService
{
    ExceptionDetails Build(Exception exception);
}
