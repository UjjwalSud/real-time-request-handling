using System.Net;

namespace RequestProcessing.Application.Common.Exceptions;
public class CustomNotImplementedException : CustomException
{
    public CustomNotImplementedException(string message, List<string>? errors = default)
        : base(message, errors, HttpStatusCode.NotImplemented)
    {
    }
}