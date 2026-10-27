using System.Threading.Channels;
using RequestProcessing.Application.Common.Messaging;

namespace RequestProcessing.Infrastructure.Messaging;

internal sealed class InProcessWorkQueue
{
    private readonly Channel<IWorkItem> _channel = Channel.CreateUnbounded<IWorkItem>(
        new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

    public ChannelWriter<IWorkItem> Writer => _channel.Writer;

    public ChannelReader<IWorkItem> Reader => _channel.Reader;
}
