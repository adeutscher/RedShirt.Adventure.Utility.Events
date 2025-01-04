using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Busses.Central;
using RedShirt.Adventure.Utility.Events.General;
using System;
using System.Linq;

namespace RedShirt.Adventure.Utility.Events.Busses.NonAsync.Struct;

public class InlineStructEventBus<TBase>(IServiceProvider serviceProvider, IEventBusErrorHandler errorHandler) :
    BaseSubscribable<TBase>,
    IInlineBranchStructEventBus<TBase>
{
    public void Publish<TEvent>(TEvent @event) where TEvent : struct, TBase
    {
        var eventType = typeof(TEvent);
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
}