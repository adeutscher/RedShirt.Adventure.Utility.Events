using RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;

namespace RedShirt.Adventure.Utility.Events.Busses.NonAsync.Struct;

public class DeferredInlineStructEventBus<TBase>
    (IDeferredEventRepository<TBase> repository) : BaseDeferredEventBus<TBase>(repository),
        IDeferredStructEventBus<TBase>
{
    public void Publish<TEvent>(TEvent @event) where TEvent : struct, TBase
    {
        repository.Enqueue(@event);
    }
}