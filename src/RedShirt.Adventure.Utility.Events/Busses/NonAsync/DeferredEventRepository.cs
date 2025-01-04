using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Busses.Central;
using RedShirt.Adventure.Utility.Events.General;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace RedShirt.Adventure.Utility.Events.Busses.NonAsync;

public class DeferredEventRepository<TBase>(IServiceProvider serviceProvider, IEventBusErrorHandler errorHandler) :
    BaseSubscribable<TBase>,
    IDeferredBranchEventRepository<TBase>
{
    private readonly SemaphoreSlim _messagesAvailable = new(0);
    private readonly ConcurrentQueue<TBase> _queue = new();

    private void HandleEvent(ref TBase @event)
    {
        var eventType = @event.GetType();

        if (!CacheSubscriptions.TryGetValue(eventType, out var subscriptions))
        {
            subscriptions = GetSubscriptions(eventType).ToList();
            CacheSubscriptions[eventType] = subscriptions;
        }

        foreach (var subscription in subscriptions)
        {
            #region Handle subscription

            var handlerType = typeof(IBusEventHandler<>).MakeGenericType(subscription.SubjectType);

            if (subscription.Callback is not null)
            {
                var callbackMethod = subscription.Callback.GetType().GetMethod(nameof(Action<TBase>.Invoke),
                    [subscription.SubjectType]);
                try
                {
                    callbackMethod?.Invoke(subscription.Callback, [@event]);
                }
                catch (Exception e)
                {
                    errorHandler.Handle(@event.GetType(), e);
                }

                continue;
            }

            var handler = subscription.Handler ?? serviceProvider.GetService(handlerType);

            if (handler is null)
            {
                // still null
                throw new InvalidOperationException(
                    $"Provider did not have a definition for {handlerType}");
            }

            // The generic type we select doesn't matter.
            // Just wanted to avoid hardcoding an "OnEvent" string that an IDE rename might not pick up on.
            var method = handler.GetType().GetMethod(nameof(IBusEventHandler<ISubscribable<TBase>>.OnEvent),
                [subscription.SubjectType]);
            try
            {
                method?.Invoke(handler, [@event]);
            }
            catch (Exception e)
            {
                errorHandler.Handle(@event.GetType(), e);
            }

            #endregion
        }
    }

    public void Enqueue(TBase @event)
    {
        _queue.Enqueue(@event);
        // signal messages available
        _messagesAvailable.Release(1);
    }

    public uint RunBatch(float maxDurationMs)
    {
        uint instances = 0;
        var threshold = TimeSpan.FromMilliseconds(maxDurationMs);
        var stopwatch = Stopwatch.StartNew();

        while (_queue.TryDequeue(out var @event))
        {
            instances++;
            HandleEvent(ref @event);
            if (stopwatch.Elapsed >= threshold)
            {
                break;
            }
        }

        stopwatch.Stop();
        return instances;
    }

    public uint RunUntilEmpty()
    {
        uint count = 0;
        while (_queue.TryDequeue(out var @event))
        {
            count++;
            HandleEvent(ref @event);
        }

        return count;
    }

    public void WaitForEvent()
    {
        _messagesAvailable.Wait();
    }
}