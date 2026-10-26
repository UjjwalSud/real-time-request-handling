namespace RequestProcessing.Infrastructure.Middleware;

public class ErrorResult
{
    public List<string> Messages { get; set; } = new();
    public string? Source { get; set; }
    public string? Exception { get; set; }
    public string? ErrorId { get; set; }
    public string? SupportMessage { get; set; }
    public int StatusCode { get; set; }

    // Populated only when detailed errors are exposed (Development + ExposeDetailedErrors).
    public string? ExceptionType { get; set; }
    public string? StackTrace { get; set; }
    public List<string>? InnerExceptions { get; set; }
}
