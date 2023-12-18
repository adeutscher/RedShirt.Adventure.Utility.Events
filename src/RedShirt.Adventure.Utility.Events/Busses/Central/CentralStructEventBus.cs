using RedShirt.Adventure.Utility.Events.Abstractions.Busses.Async;
using RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;

namespace RedShirt.Adventure.Utility.Events.Busses.Central;

public class CentralStructEventBus<TBase>(IAsyncDeferredEventRepository<TBase> background,
    IDeferredEventRepository<TBase> foreground) : ICentralStructEventBus<TBase>
{
    public IEventSubscription<TBase> SubmitBackgroundSubscriptionRequest<TEvent>(
        EventBusSubscriptionRequest<TEvent> request) where TEvent : TBase
    {
        return background.SubmitSubscriptionRequest(request);
    }

    public IEventSubscription<TBase> SubmitForegroundSubscriptionRequest<TEvent>(
        EventBusSubscriptionRequest<TEvent> request) where TEvent : TBase
    {
        return foreground.SubmitSubscriptionRequest(request);
    }

    public void Publish<TEvent>(TEvent @event) where TEvent : struct, TBase
    {
        background.Enqueue(@event);
        foreground.Enqueue(@event);
    }

    public bool Unsubscribe(IEventSubscription<TBase> subscription)
    {
        var responseBackground = background.Unsubscribe(subscription);
        var responseForeground = foreground.Unsubscribe(subscription);
        return responseBackground || responseForeground;
    }
}