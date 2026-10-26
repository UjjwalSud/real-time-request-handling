using System.Net;
using RequestProcessing.Application.Common.Exceptions;
using RequestProcessing.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Context;

namespace RequestProcessing.Infrastructure.Middleware;

internal class ExceptionMiddleware : IMiddleware
{
    private const string UnexpectedErrorMessage = "An unexpected error occurred.";

    private readonly ICurrentUser _currentUser;
    private readonly ISerializerService _jsonSerializer;
    private readonly IWebHostEnvironment _environment;
    private readonly ExceptionHandlingSettings _exceptionHandlingSettings;
    private readonly IExceptionDetailService _exceptionDetailService;

    public ExceptionMiddleware(
        ICurrentUser currentUser,
        ISerializerService jsonSerializer,
        IWebHostEnvironment environment,
        IOptions<ExceptionHandlingSettings> exceptionHandlingSettings,
        IExceptionDetailService exceptionDetailService)
    {
        _currentUser = currentUser;
        _jsonSerializer = jsonSerializer;
        _environment = environment;
        _exceptionHandlingSettings = exceptionHandlingSettings.Value;
        _exceptionDetailService = exceptionDetailService;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            var originalException = exception;

            string email = _currentUser.GetUserEmail() is string userEmail ? userEmail : "Anonymous";
            var userId = _currentUser.GetUserId();
            var tenantId = _currentUser.GetTenant();
            if (userId != Guid.Empty) LogContext.PushProperty("UserId", userId);
            LogContext.PushProperty("UserEmail", email);
            if (tenantId != -1) LogContext.PushProperty("Tenant", tenantId);

            string errorId = Guid.NewGuid().ToString();
            LogContext.PushProperty("ErrorId", errorId);

            if (exception is not CustomException && exception.InnerException != null)
            {
                while (exception.InnerException != null)
                {
                    exception = exception.InnerException;
                }
            }

            bool exposeDetailedErrors = _environment.IsDevelopment() || _exceptionHandlingSettings.ExposeDetailedErrors;

            // Always build full details once; used for server logs always, and for the
            // client response only when exposeDetailedErrors is true.
            var details = _exceptionDetailService.Build(originalException);
            var errorResult = BuildErrorResult(exception, details, errorId, exposeDetailedErrors);

            if (errorResult.StatusCode >= (int)HttpStatusCode.InternalServerError)
            {
                // Unexpected server fault: log at Error with the full details.
                Log.Error(
                    originalException,
                    "Request failed. ErrorId={ErrorId} ExceptionType={ExceptionType} Message={Message} Source={Source} InnerExceptions={InnerExceptions} StackTrace={StackTrace} StatusCode={StatusCode} Path={Path} Method={Method}",
                    errorId,
                    details.ExceptionType,
                    details.Message,
                    details.Source,
                    details.InnerExceptions,
                    details.StackTrace,
                    errorResult.StatusCode,
                    context.Request.Path.Value,
                    context.Request.Method);
            }
            else
            {
                // Expected client/business outcome (validation, not-found, conflict, etc.):
                // log at Warning without a stack trace to avoid alert noise.
                Log.Warning(
                   originalException,
                   "Request failed. ErrorId={ErrorId} ExceptionType={ExceptionType} Message={Message} Source={Source} InnerExceptions={InnerExceptions} StackTrace={StackTrace} StatusCode={StatusCode} Path={Path} Method={Method}",
                   errorId,
                   details.ExceptionType,
                   details.Message,
                   details.Source,
                   details.InnerExceptions,
                   details.StackTrace,
                   errorResult.StatusCode,
                   context.Request.Path.Value,
                   context.Request.Method);
            }

            var response = context.Response;
            if (!response.HasStarted)
            {
                response.ContentType = "application/json";
                response.StatusCode = errorResult.StatusCode;
                await response.WriteAsync(_jsonSerializer.Serialize(errorResult));
            }
            else
            {
                Log.Warning("Can't write error response. Response has already started.");
            }
        }
    }

    private static ErrorResult BuildErrorResult(
        Exception exception,
        ExceptionDetails details,
        string errorId,
        bool exposeDetailedErrors)
    {
        var errorResult = new ErrorResult
        {
            ErrorId = errorId,
            SupportMessage = string.Format(
                "Provide the ErrorId {0} to the support team for further analysis.",
                errorId)
        };

        if (IsAllowlistedClientException(exception))
        {
            var custom = (CustomException)exception;
            errorResult.StatusCode = (int)custom.StatusCode;
            errorResult.Exception = custom.Message;
            errorResult.Source = null;
            if (custom.ErrorMessages is not null)
            {
                errorResult.Messages = custom.ErrorMessages;
            }

            return errorResult;
        }

        if (exception is KeyNotFoundException)
        {
            errorResult.StatusCode = (int)HttpStatusCode.NotFound;
            errorResult.Exception = "The requested resource was not found.";
            errorResult.Source = null;
            return errorResult;
        }

        if (exception is CustomNotImplementedException customNotImplemented)
        {
            errorResult.StatusCode = (int)customNotImplemented.StatusCode;
        }
        else if (exception is CustomException customException)
        {
            errorResult.StatusCode = (int)customException.StatusCode;
        }
        else
        {
            errorResult.StatusCode = (int)HttpStatusCode.InternalServerError;
        }

        if (exposeDetailedErrors)
        {
            errorResult.Source = details.Source;
            errorResult.Exception = details.Message;
            errorResult.ExceptionType = details.ExceptionType;
            errorResult.StackTrace = details.StackTrace;
            errorResult.InnerExceptions = details.InnerExceptions;
            if (exception is CustomException custom && custom.ErrorMessages is not null)
            {
                errorResult.Messages = custom.ErrorMessages;
            }
        }
        else
        {
            errorResult.Source = null;
            errorResult.Exception = UnexpectedErrorMessage;
            errorResult.Messages = new List<string>();
        }

        return errorResult;
    }

    private static bool IsAllowlistedClientException(Exception exception) =>
        exception is ValidationException
            or NotFoundException
            or ForbiddenException
            or UnauthorizedException
            or ConflictException
            or BadRequestException
        || (exception is CustomException custom
            && (int)custom.StatusCode is >= 400 and < 500
            && exception is not InternalServerException
            && exception is not CustomNotImplementedException);
}
