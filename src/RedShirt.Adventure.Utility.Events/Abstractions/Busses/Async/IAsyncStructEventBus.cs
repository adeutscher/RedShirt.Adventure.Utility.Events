using RedShirt.Adventure.Utility.Events.Abstractions.General;
using System.Threading;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.Abstractions.Busses.Async;

public interface IAsyncStructEventBus<TBase> : ISubscribable<TBase>
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : struct, TBase;
}

public interface IAsyncInlineStructEventBus<TBase> : IAsyncStructEventBus<TBase>;