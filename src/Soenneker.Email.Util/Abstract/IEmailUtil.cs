using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Soenneker.Messages.Base;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Email.Util.Abstract;

/// <summary>
/// Queues message envelopes for transmission to Azure Service Bus.
/// </summary>
public interface IEmailUtil
{
    /// <summary>
    /// Places a message on the transmitter's in-process background queue for later delivery to Azure Service Bus.
    /// </summary>
    /// <typeparam name="T">Message envelope type.</typeparam>
    /// <param name="msgModel">Message to queue.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>A task that completes when the background queue accepts the work item.</returns>
    [RequiresUnreferencedCode("Use the JsonSerializerContext overload to preserve message members when trimming.")]
    [RequiresDynamicCode("Use the JsonSerializerContext overload to avoid reflection-based message serialization.")]
    ValueTask PlaceOnQueue<T>(T msgModel, CancellationToken cancellationToken = default) where T : Message;

    /// <summary>
    /// Places a message on the transmitter's in-process background queue for later delivery to Azure Service Bus.
    /// </summary>
    /// <typeparam name="T">Message envelope type.</typeparam>
    /// <param name="msgModel">Message to queue.</param>
    /// <param name="jsonContext">Generated metadata for the concrete message type.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>A task that completes when the background queue accepts the work item.</returns>
    /// <exception cref="System.NotSupportedException">The implementation does not support generated JSON metadata.</exception>
    ValueTask PlaceOnQueue<T>(T msgModel, JsonSerializerContext jsonContext, CancellationToken cancellationToken = default) where T : Message
        => throw new System.NotSupportedException("This implementation does not support generated JSON metadata.");
}
