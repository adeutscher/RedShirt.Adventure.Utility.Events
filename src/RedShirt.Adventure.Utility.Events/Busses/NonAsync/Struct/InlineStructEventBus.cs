using RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.General;
using System;
using System.Linq;

namespace RedShirt.Adventure.Utility.Events.Busses.NonAsync.Struct;

public class InlineStructEventBus<TBase>(IServiceProvider serviceProvider, IEventBusErrorHandler errorHandler) :
    BaseSubscribable<TBase>,
    IInlineStructEventBus<TBase>
{
    public void Publish<TEvent>(TEvent @event) where TEvent : struct, TBase
    {
        #region Send event to subscriptions to direct type

        if (SubscriptionDictionaries.TryGetValue(typeof(TEvent), out var typeSubscribers))
        {
            // Direct subscriptions found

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

                if (subscription.Handler is not IEventHandler<TEvent> handler)
                {
                    handler = serviceProvider.GetService(typeof(IEventHandler<TEvent>)) as IEventHandler<TEvent>;
                    if (handler is null)
                    {
                        throw new InvalidOperationException(
                            $"Provider did not have a definition for {typeof(IEventHandler<TEvent>)}");
                    }
                }

                try
                {
                    handler.OnEvent(@event);
                }
                catch (Exception e)
                {
                    errorHandler.Handle(@event.GetType(), e);
                }
            }
        }

        #endregion

        #region Send event to subscriptions to ancestor types

        var eventType = typeof(TEvent);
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

                var handler = subscription.Handler ?? serviceProvider.GetService(handlerType);

                if (handler is null)
                {
                    // still null
                    throw new InvalidOperationException(
                        $"Provider did not have a definition for {handlerType}");
                }

                // The generic type we select doesn't matter.
                // Just wanted to avoid hardcoding an "OnEvent" string that an IDE rename might not pick up on.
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
            }
        }

        #endregion
    }
}