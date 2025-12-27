using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;

namespace RedShirt.Adventure.Utility.Events.Abstractions.General;

public interface ICentralEventBus<TBase>
{
    IEventSubscription<TBase> SubmitBackgroundSubscriptionRequest<TEvent>(EventBusSubscriptionRequest<TEvent> request)
        where TEvent : TBase;

    IEventSubscription<TBase> SubmitForegroundSubscriptionRequest<TEvent>(EventBusSubscriptionRequest<TEvent> request)
        where TEvent : TBase;

    IEventSubscription<TBase> SubmitImmediateSubscriptionRequest<TEvent>(EventBusSubscriptionRequest<TEvent> request)
        where TEvent : TBase;

    bool Unsubscribe(IEventSubscription<TBase> subscription);
}