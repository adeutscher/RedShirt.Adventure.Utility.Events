using RedShirt.Adventure.Utility.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Abstractions.NonAsync.Models;
using RedShirt.Adventure.Utility.Events.Abstractions.NonAsync.Services;
using RedShirt.Adventure.Utility.Events.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RedShirt.Adventure.Utility.Events.NonAsync.Flexible.Inline.Services;

public class InlineFlexibleEventBus<TBase>(IServiceProvider serviceProvider) : IFlexibleEventBus<TBase>
    where TBase : class
{
    internal readonly Dictionary<Type, SortedDictionary<ulong, StorageValue>>
        SubscriptionDictionaries = new();

    internal readonly Dictionary<Type, TypeState> TypeStates = new();

    public void Publish<TEvent>(TEvent @event) where TEvent : class, TBase
    {
        #region Send event to subscriptions to direct type

        if (SubscriptionDictionaries.TryGetValue(typeof(TEvent), out var typeSubscribers))
        {
            // Direct subscriptions found

            // ReSharper disable once ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
            foreach (var subscription in typeSubscribers.Values)
            {
                if (subscription.Handler is not IEventHandler<TEvent> handler)
                {
                    handler = serviceProvider.GetService(typeof(IEventHandler<TEvent>)) as IEventHandler<TEvent>;
                    if (handler is null)
                    {
                        throw new InvalidOperationException(
                            $"Provider did not have a definition for {typeof(IEventHandler<TEvent>)}");
                    }
                }

                handler.OnEvent(@event);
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
                if (!subscription.AllowInheritors)
                {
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
                var method = handler.GetType().GetMethod(nameof(IEventHandler<IUnsubscribable<TBase>>.OnEvent),
                    new[] {subscriptionList.Key});
                method.Invoke(handler, new object[] {@event});
            }
        }

        #endregion
    }

    public IEventSubscription<TBase> SubmitSubscriptionRequest<TEvent>(
        FlexibleSubscriptionRequest<TEvent> request)
        where TEvent : class, TBase
    {
        var handler = request.Handler;
        if (request.Callback is not null && handler is not null)
        {
            throw new ArgumentException("Request cannot contain multiple execution options.");
        }

        if (request.Callback is not null)
        {
            handler = new CallbackHandler<TEvent>(request.Callback);
        }

        if (handler is not null && request.DrawHandlerFromServiceProvider)
        {
            throw new ArgumentException("Request cannot contain multiple execution options.");
        }

        if (handler is null && !request.DrawHandlerFromServiceProvider)
        {
            throw new ArgumentException("No execution option provided.");
        }

        var type = typeof(TEvent);
        if (!SubscriptionDictionaries.TryGetValue(type, out var typeSubscribers))
        {
            typeSubscribers = SubscriptionDictionaries[type] = new SortedDictionary<ulong, StorageValue>();
        }

        var storageValue = new StorageValue
        {
            Handler = handler,
            AllowInheritors = request.ReceiveInheritorEvents
        };

        if (!TypeStates.TryGetValue(type, out var typeState))
        {
            typeState = new TypeState();
            TypeStates[type] = typeState;
        }

        var subscription = new EventSubscription<TBase>(this, typeof(TEvent), typeState.LastId++);

        typeSubscribers[subscription.Id] = storageValue;

        return subscription;
    }

    public bool Unsubscribe(IEventSubscription<TBase> subscription)
    {
        if (subscription is not EventSubscription<TBase> subscriptionCast
            || !ReferenceEquals(this, subscriptionCast.BusObjectReference))
        {
            return false;
        }

        // ReSharper disable once ConvertIfStatementToReturnStatement
        if (!SubscriptionDictionaries.TryGetValue(subscriptionCast.Type, out var typeSubscribers))
        {
            // No subscription of type to unsubscribe from
            return false;
        }

        var result = typeSubscribers.Remove(subscriptionCast.Id);
        if (typeSubscribers.Count == 0)
        {
            SubscriptionDictionaries.Remove(subscriptionCast.Type);
        }

        return result;
    }

    internal class CallbackHandler<TEvent>(Action<TEvent> callback) : IEventHandler<TEvent>
        where TEvent : class, TBase
    {
        public void OnEvent(TEvent @event)
        {
            callback(@event);
        }
    }

    internal class TypeState
    {
        public ulong LastId { get; set; }
    }

    internal class StorageValue
    {
        public object Handler { get; set; }
        public bool AllowInheritors { get; set; }
    }
}