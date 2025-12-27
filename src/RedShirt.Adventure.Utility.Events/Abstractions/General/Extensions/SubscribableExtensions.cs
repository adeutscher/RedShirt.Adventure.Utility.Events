using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.Abstractions.General.Extensions;

public static class SubscribableExtensions
{
    public static IEventSubscription<TBase> Subscribe<TEvent, TBase>(
        this ISubscribable<TBase> bus, Action<TEvent> callback)
        where TEvent : TBase
    {
        return bus.SubmitSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            AsyncCallback = null,
            AsyncHandler = null,
            Callback = callback,
            Handler = null,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> Subscribe<TEvent, TBase>(
        this ISubscribable<TBase> bus, Func<TEvent, CancellationToken, Task> callback)
        where TEvent : TBase
    {
        return bus.SubmitSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            AsyncCallback = callback,
            AsyncHandler = null,
            Callback = null,
            Handler = null,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> Subscribe<TEvent, TBase>(
        this ISubscribable<TBase> bus, IAsyncBusEventHandler<TEvent> handler)
        where TEvent : TBase
    {
        return bus.SubmitSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            Handler = null,
            AsyncHandler = handler,
            DrawAsyncHandlerFromServiceProvider = false,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> Subscribe<TEvent, TBase>(
        this ISubscribable<TBase> bus, IBusEventHandler<TEvent> handler)
        where TEvent : TBase
    {
        return bus.SubmitSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            Handler = handler,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeAsyncHandlerFromProvider<TEvent, TBase>(
        this ISubscribable<TBase> bus) where TEvent : TBase
    {
        return bus.SubmitSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            AsyncCallback = null,
            Callback = null,
            Handler = null,
            DrawHandlerFromServiceProvider = false,
            DrawAsyncHandlerFromServiceProvider = true
        });
    }

    public static IEventSubscription<TBase> SubscribeHandlerFromProvider<TEvent, TBase>(
        this ISubscribable<TBase> bus) where TEvent : TBase
    {
        return bus.SubmitSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            AsyncCallback = null,
            Callback = null,
            Handler = null,
            DrawHandlerFromServiceProvider = true,
            DrawAsyncHandlerFromServiceProvider = false
        });
    }
}