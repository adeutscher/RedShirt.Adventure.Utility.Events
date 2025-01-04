using RedShirt.Adventure.Utility.Events.Abstractions.Busses.Async;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.General;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.Busses.Async.Struct;

public class AsyncInlineStructEventBus<TBase>(IServiceProvider serviceProvider, IEventBusErrorHandler errorHandler) :
    BaseAsyncSubscribable<TBase>,
    IAsyncInlineStructEventBus<TBase>
{
    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : struct, TBase
    {
        var eventType = typeof(TEvent);
        if (!CacheSubscriptions.TryGetValue(eventType, out var subscriptions))
        {
            subscriptions = GetSubscriptions(eventType).ToList();
            CacheSubscriptions[eventType] = subscriptions;
        }

        foreach (var subscription in subscriptions)
        {
            var handlerType = typeof(IBusEventHandler<>).MakeGenericType(subscription.SubjectType);
            var asyncHandlerType = typeof(IAsyncBusEventHandler<>).MakeGenericType(subscription.SubjectType);

            if (subscription.Callback is not null)
            {
                var callbackMethod = subscription.Callback.GetType().GetMethod(nameof(Action<TBase>.Invoke),
                    [subscription.SubjectType]);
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
                var method = handler.GetType().GetMethod(nameof(IBusEventHandler<ISubscribable<TBase>>.OnEvent),
                    new[] {subscription.SubjectType});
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
                nameof(IAsyncBusEventHandler<ISubscribable<TBase>>.OnEventAsync),
                new[] {subscription.SubjectType, typeof(CancellationToken)});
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
}