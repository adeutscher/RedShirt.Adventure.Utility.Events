using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;

namespace RedShirt.Adventure.Utility.Events.Abstractions.General;

public interface ISubscribable<TBase>
{
    IEventSubscription<TBase> SubmitSubscriptionRequest<TEvent>(EventBusSubscriptionRequest<TEvent> request)
        where TEvent : TBase;

    bool Unsubscribe(IEventSubscription<TBase> subscription);
}