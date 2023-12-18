using RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;

namespace RedShirt.Adventure.Utility.Events.Busses.NonAsync.Class;

public class DeferredInlineClassEventBus<TBase>
    (IDeferredEventRepository<TBase> repository) : BaseDeferredEventBus<TBase>(repository),
        IDeferredClassEventBus<TBase>
{
    public void Publish<TEvent>(TEvent @event) where TEvent : class, TBase
    {
        repository.Enqueue(@event);
    }
}