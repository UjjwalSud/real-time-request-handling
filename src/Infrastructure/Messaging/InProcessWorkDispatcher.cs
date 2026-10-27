using RequestProcessing.Application.Common.Messaging;

namespace RequestProcessing.Infrastructure.Messaging;

internal sealed class InProcessWorkDispatcher(InProcessWorkQueue queue) : IWorkDispatcher
{
    public ValueTask DispatchAsync(IWorkItem work, CancellationToken cancellationToken = default) =>
        queue.Writer.WriteAsync(work, cancellationToken);
}
