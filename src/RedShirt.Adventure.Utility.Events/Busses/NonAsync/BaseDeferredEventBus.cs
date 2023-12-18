using RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;

namespace RedShirt.Adventure.Utility.Events.Busses.NonAsync;

public abstract class BaseDeferredEventBus<TBase>(IDeferredEventRepository<TBase> repository) : ISubscribable<TBase>
{
    public IEventSubscription<TBase> SubmitSubscriptionRequest<TEvent>(EventBusSubscriptionRequest<TEvent> request)
        where TEvent : TBase
    {
        return repository.SubmitSubscriptionRequest(request);
    }

    public bool Unsubscribe(IEventSubscription<TBase> subscription)
    {
        return repository.Unsubscribe(subscription);
    }
}