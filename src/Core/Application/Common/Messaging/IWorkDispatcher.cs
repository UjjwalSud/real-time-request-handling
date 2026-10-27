namespace RequestProcessing.Application.Common.Messaging;

public interface IWorkDispatcher
{
    ValueTask DispatchAsync(IWorkItem work, CancellationToken cancellationToken = default);
}
