using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Soenneker.Email.Util.Abstract;
using Soenneker.Messages.Base;
using Soenneker.ServiceBus.Transmitter.Abstract;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Email.Util;

public sealed class EmailUtil : IEmailUtil
{
    private readonly IServiceBusTransmitter _serviceBusTransmitter;

    public EmailUtil(IServiceBusTransmitter serviceBusTransmitter)
    {
        _serviceBusTransmitter = serviceBusTransmitter;
    }

    [RequiresUnreferencedCode("Use the JsonSerializerContext overload to preserve message members when trimming.")]
    [RequiresDynamicCode("Use the JsonSerializerContext overload to avoid reflection-based message serialization.")]
    public ValueTask PlaceOnQueue<T>(T msgModel, CancellationToken cancellationToken = default) where T : Message
    {
        return _serviceBusTransmitter.SendMessage(msgModel, cancellationToken: cancellationToken);
    }

    public ValueTask PlaceOnQueue<T>(T msgModel, JsonSerializerContext jsonContext, CancellationToken cancellationToken = default) where T : Message
    {
        return _serviceBusTransmitter.SendMessage(msgModel, jsonContext, cancellationToken: cancellationToken);
    }
}
