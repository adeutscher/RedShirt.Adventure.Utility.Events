using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.Abstractions.General.Extensions;

public static class CentralBusExtensions
{
    public static IEventSubscription<TBase> SubscribeBackground<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, Action<TEvent> callback)
        where TEvent : TBase
    {
        return bus.SubmitBackgroundSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = callback,
            Handler = null,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeBackground<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, Func<TEvent, CancellationToken, Task> callback)
        where TEvent : TBase
    {
        return bus.SubmitBackgroundSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            AsyncCallback = callback,
            Handler = null,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeBackground<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, IAsyncBusEventHandler<TEvent> handler)
        where TEvent : TBase
    {
        return bus.SubmitBackgroundSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            AsyncHandler = handler,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeBackground<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, IBusEventHandler<TEvent> handler)
        where TEvent : TBase
    {
        return bus.SubmitBackgroundSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            Handler = handler,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeBackgroundHandlerFromProvider<TEvent, TBase>(
        this ICentralEventBus<TBase> bus)
        where TEvent : TBase
    {
        return bus.SubmitBackgroundSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            Handler = null,
            DrawHandlerFromServiceProvider = true
        });
    }

    public static IEventSubscription<TBase> SubscribeForeground<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, Action<TEvent> callback)
        where TEvent : TBase
    {
        return bus.SubmitForegroundSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = callback,
            Handler = null,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeForeground<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, Func<TEvent, CancellationToken, Task> callback)
        where TEvent : TBase
    {
        return bus.SubmitForegroundSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            AsyncCallback = callback,
            Handler = null,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeForeground<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, IBusEventHandler<TEvent> handler)
        where TEvent : TBase
    {
        return bus.SubmitForegroundSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            Handler = handler,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeForegroundHandlerFromProvider<TEvent, TBase>(
        this ICentralEventBus<TBase> bus)
        where TEvent : TBase
    {
        return bus.SubmitForegroundSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            Handler = null,
            DrawHandlerFromServiceProvider = true
        });
    }

    public static IEventSubscription<TBase> SubscribeImmediate<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, Action<TEvent> callback)
        where TEvent : TBase
    {
        return bus.SubmitImmediateSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = callback,
            Handler = null,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeImmediate<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, Func<TEvent, CancellationToken, Task> callback)
        where TEvent : TBase
    {
        return bus.SubmitImmediateSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            AsyncCallback = callback,
            Handler = null,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeImmediate<TEvent, TBase>(
        this ICentralEventBus<TBase> bus, IBusEventHandler<TEvent> handler)
        where TEvent : TBase
    {
        return bus.SubmitImmediateSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            Handler = handler,
            DrawHandlerFromServiceProvider = false
        });
    }

    public static IEventSubscription<TBase> SubscribeImmediateHandlerFromProvider<TEvent, TBase>(
        this ICentralEventBus<TBase> bus)
        where TEvent : TBase
    {
        return bus.SubmitImmediateSubscriptionRequest(new EventBusSubscriptionRequest<TEvent>
        {
            Callback = null,
            Handler = null,
            DrawHandlerFromServiceProvider = true
        });
    }
}