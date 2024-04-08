using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;

namespace RedShirt.Adventure.Utility.Events.Busses.Central;

public class CentralClassEventBus<TBase>(
    IAsyncDeferredBranchEventRepository<TBase> background,
    IDeferredBranchEventRepository<TBase> foreground,
    IInlineBranchClassEventBus<TBase> immediate) : ICentralClassEventBus<TBase>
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

    public IEventSubscription<TBase> SubmitImmediateSubscriptionRequest<TEvent>(
        EventBusSubscriptionRequest<TEvent> request) where TEvent : TBase
    {
        return immediate.SubmitSubscriptionRequest(request);
    }

    public void Publish<TEvent>(TEvent @event) where TEvent : class, TBase
    {
        if (background.HasSubscriptions(typeof(TEvent)))
        {
            background.Enqueue(@event);
        }

        if (foreground.HasSubscriptions(typeof(TEvent)))
        {
            foreground.Enqueue(@event);
        }

        if (immediate.HasSubscriptions(typeof(TEvent)))
        {
            immediate.Publish(@event);
        }
    }

    public bool Unsubscribe(IEventSubscription<TBase> subscription)
    {
        var responseBackground = background.Unsubscribe(subscription);
        var responseForeground = foreground.Unsubscribe(subscription);
        var responseImmediate = immediate.Unsubscribe(subscription);
        return responseBackground || responseForeground || responseImmediate;
    }
}