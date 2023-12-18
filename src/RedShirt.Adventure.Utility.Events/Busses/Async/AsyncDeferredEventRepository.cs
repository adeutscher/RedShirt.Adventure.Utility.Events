using RedShirt.Adventure.Utility.Events.Abstractions.Busses.Async;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.General;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.Busses.Async;

public class AsyncDeferredEventRepository<TBase>(IServiceProvider serviceProvider, IEventBusErrorHandler errorHandler) :
    BaseAsyncSubscribable<TBase>,
    IAsyncDeferredEventRepository<TBase>
{
    private readonly SemaphoreSlim _messagesAvailable = new(0);
    private readonly ConcurrentQueue<TBase> _queue = new();

    private async Task HandleEventAsync(TBase @event, CancellationToken cancellationToken)
    {
        var eventType = @event.GetType();

        #region Send event to subscriptions to direct type

        if (SubscriptionDictionaries.TryGetValue(eventType, out var typeSubscribers))
        {
            // Direct subscriptions found

            var handlerType = typeof(IEventHandler<>).MakeGenericType(eventType);
            var asyncHandlerType = typeof(IAsyncEventHandler<>).MakeGenericType(eventType);

            // ReSharper disable once ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
            foreach (var subscription in typeSubscribers.Values)
            {
                if (subscription.Callback is not null)
                {
                    var callbackMethod = subscription.Callback.GetType().GetMethod(nameof(Action<TBase>.Invoke),
                        new[] {@event.GetType()});
                    try
                    {
                        callbackMethod?.Invoke(subscription.Callback, new object[] {@event});
                    }
                    catch (Exception e)
                    {
                        errorHandler.Handle(@event.GetType(), e);
                    }

                    continue;
                }

                if (subscription.AsyncCallback is not null)
                {
                    var callbackMethod = subscription.AsyncCallback.GetType().GetMethod(nameof(Func<TBase>.Invoke));
                    var task = callbackMethod!.Invoke(subscription.AsyncCallback,
                        new object[] {@event, cancellationToken}) as Task;
                    await task!;
                    continue;
                }

                if (subscription.ProviderType == ProviderHandlerType.NonAsync || subscription.Handler is not null)
                {
                    var handler = subscription.Handler ?? serviceProvider.GetService(handlerType);

                    if (handler is null)
                    {
                        // still null
                        throw new InvalidOperationException(
                            $"Provider did not have a definition for {handlerType}");
                    }

                    // The generic type we select doesn't matter.
                    // Just wanted to avoid hard-coding an "OnEvent" string that an IDE rename might not pick up on.
                    var method = handler.GetType().GetMethod(nameof(IEventHandler<ISubscribable<TBase>>.OnEvent),
                        new[] {eventType});
                    try
                    {
                        method?.Invoke(handler, new object[] {@event});
                    }
                    catch (Exception e)
                    {
                        errorHandler.Handle(@event.GetType(), e);
                    }

                    continue;
                }

                var asyncHandler = subscription.AsyncHandler;
                if (asyncHandler is null && subscription.ProviderType == ProviderHandlerType.Async)
                {
                    asyncHandler = serviceProvider.GetService(asyncHandlerType);
                }

                if (asyncHandler is null)
                {
                    throw new InvalidOperationException(
                        $"Provider did not have a definition for {asyncHandlerType}");
                }

                // The generic type we select doesn't matter.
                // Just wanted to avoid hard-coding an "OnEventAsync" string that an IDE rename might not pick up on.
                var asyncMethod = asyncHandler.GetType().GetMethod(
                    nameof(IAsyncEventHandler<ISubscribable<TBase>>.OnEventAsync),
                    new[] {eventType, typeof(CancellationToken)});
                try
                {
                    await (asyncMethod!.Invoke(asyncHandler, new object[] {@event, cancellationToken}) as Task)!;
                }
                catch (Exception e)
                {
                    errorHandler.Handle(@event.GetType(), e);
                }
            }
        }

        #endregion

        #region Send event to subscriptions to ancestor types

        var ancestorSubscriptions =
            SubscriptionDictionaries
                .Where(kvp =>
                    kvp.Key != eventType
                    && kvp.Key.IsAssignableFrom(eventType)
                );

        foreach (var subscriptionList in ancestorSubscriptions)
        {
            // Create once in case we need to use dependency injection
            var handlerType = typeof(IEventHandler<>).MakeGenericType(subscriptionList.Key);
            var asyncHandlerType = typeof(IAsyncEventHandler<>).MakeGenericType(subscriptionList.Key);

            // ReSharper disable once ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
            foreach (var subscription in subscriptionList.Value.Values)
            {
                if (subscription.Callback is not null)
                {
                    var callbackMethod = subscription.Callback.GetType().GetMethod(nameof(Action<TBase>.Invoke),
                        new[] {subscriptionList.Key});
                    try
                    {
                        callbackMethod?.Invoke(subscription.Callback, new object[] {@event});
                    }
                    catch (Exception e)
                    {
                        errorHandler.Handle(@event.GetType(), e);
                    }

                    continue;
                }

                if (subscription.AsyncCallback is not null)
                {
                    var callbackMethod = subscription.AsyncCallback.GetType().GetMethod(nameof(Func<TBase>.Invoke));
                    try
                    {
                        var task = callbackMethod!.Invoke(subscription.AsyncCallback,
                            new object[] {@event, cancellationToken}) as Task;
                        await task!;
                    }
                    catch (Exception e)
                    {
                        errorHandler.Handle(@event.GetType(), e);
                    }

                    continue;
                }

                if (subscription.ProviderType == ProviderHandlerType.NonAsync || subscription.Handler is not null)
                {
                    var handler = subscription.Handler ?? serviceProvider.GetService(handlerType);

                    if (handler is null)
                    {
                        // still null
                        throw new InvalidOperationException(
                            $"Provider did not have a definition for {handlerType}");
                    }

                    // The generic type we select doesn't matter.
                    // Just wanted to avoid hard-coding an "OnEvent" string that an IDE rename might not pick up on.
                    var method = handler.GetType().GetMethod(nameof(IEventHandler<ISubscribable<TBase>>.OnEvent),
                        new[] {subscriptionList.Key});
                    try
                    {
                        method?.Invoke(handler, new object[] {@event});
                    }
                    catch (Exception e)
                    {
                        errorHandler.Handle(@event.GetType(), e);
                    }

                    continue;
                }

                var asyncHandler = subscription.AsyncHandler;
                if (asyncHandler is null && subscription.ProviderType == ProviderHandlerType.Async)
                {
                    asyncHandler = serviceProvider.GetService(asyncHandlerType);
                }

                if (asyncHandler is null)
                {
                    throw new InvalidOperationException(
                        $"Provider did not have a definition for {asyncHandlerType}");
                }

                // The generic type we select doesn't matter.
                // Just wanted to avoid hard-coding an "OnEventAsync" string that an IDE rename might not pick up on.
                var asyncMethod = asyncHandler.GetType().GetMethod(
                    nameof(IAsyncEventHandler<ISubscribable<TBase>>.OnEventAsync),
                    new[] {subscriptionList.Key, typeof(CancellationToken)});
                try
                {
                    await (asyncMethod!.Invoke(asyncHandler, new object[] {@event, cancellationToken}) as Task)!;
                }
                catch (Exception e)
                {
                    errorHandler.Handle(@event.GetType(), e);
                }
            }
        }

        #endregion
    }

    public void Enqueue(TBase @event)
    {
        _queue.Enqueue(@event);
        // signal messages available
        _messagesAvailable.Release(1);
    }

    public async Task<uint> RunBatchAsync(float maxDurationMs, CancellationToken cancellationToken = default)
    {
        uint instances = 0;
        var threshold = TimeSpan.FromMilliseconds(maxDurationMs);
        var stopwatch = Stopwatch.StartNew();

        while (_queue.TryDequeue(out var @event))
        {
            instances++;
            await HandleEventAsync(@event, cancellationToken);
            if (stopwatch.Elapsed >= threshold)
            {
                break;
            }
        }

        stopwatch.Stop();
        return instances;
    }

    public async Task<uint> RunUntilEmptyAsync(CancellationToken cancellationToken = default)
    {
        uint count = 0;
        while (!cancellationToken.IsCancellationRequested && _queue.TryDequeue(out var @event))
        {
            count++;
            await HandleEventAsync(@event, cancellationToken);
        }

        return count;
    }

    public Task WaitForEventAsync(CancellationToken cancellationToken = default)
    {
        return _messagesAvailable.WaitAsync(cancellationToken);
    }
}