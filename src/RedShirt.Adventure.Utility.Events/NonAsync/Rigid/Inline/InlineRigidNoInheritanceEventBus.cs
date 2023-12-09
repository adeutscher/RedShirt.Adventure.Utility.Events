#nullable enable
using RedShirt.Adventure.Utility.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Abstractions.NonAsync.Models;
using RedShirt.Adventure.Utility.Events.Abstractions.NonAsync.Services;
using RedShirt.Adventure.Utility.Events.Models;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("RedShirt.Adventure.Utility.Events.UnitTests")]

namespace RedShirt.Adventure.Utility.Events.NonAsync.Rigid.Inline;

public class InlineRigidNoInheritanceEventBus<TBase> : IRigidEventBus<TBase> where TBase : class
{
    protected readonly IServiceProvider ServiceProvider;

    protected readonly Dictionary<Type, SortedDictionary<ulong, StorageValue>>
        SubscriptionDictionaries = new();

    private readonly Dictionary<Type, TypeState> _typeStates = new();

    public InlineRigidNoInheritanceEventBus(IServiceProvider serviceProvider)
        // ReSharper disable once ConvertToPrimaryConstructor
    {
        ServiceProvider = serviceProvider;
    }

    public virtual void Publish<TEvent>(TEvent @event) where TEvent : class, TBase
    {
        if (!SubscriptionDictionaries.TryGetValue(typeof(TEvent), out var typeSubscribers))
        {
            // No subscriptions, ignore event
            return;
        }

        // ReSharper disable once ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
        foreach (var subscription in typeSubscribers.Values)
        {
            if (subscription.Handler is not IEventHandler<TEvent> handler)
            {
                handler = ServiceProvider.GetService(typeof(IEventHandler<TEvent>)) as IEventHandler<TEvent>;
                if (handler is null)
                {
                    throw new InvalidOperationException(
                        $"Provider did not have a definition for {typeof(IEventHandler<TEvent>)}");
                }
            }

            handler.OnEvent(@event);
        }
    }

    public IEventSubscription<TBase> SubmitSubscriptionRequest<TEvent>(
        RigidSubscriptionRequest<TEvent> request)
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
            Handler = handler
        };

        if (!_typeStates.TryGetValue(type, out var typeState))
        {
            typeState = new TypeState();
            _typeStates[type] = typeState;
        }

        var subscription = new EventSubscription<TBase>(this, type, typeState.LastId++);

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

        var resultA = typeSubscribers.Remove(subscriptionCast.Id);
        var resultB = true;
        if (typeSubscribers.Count == 0)
        {
            resultB = SubscriptionDictionaries.Remove(subscriptionCast.Type);
        }

        return resultA && resultB;
    }

    internal class CallbackHandler<TEvent> : IEventHandler<TEvent> where TEvent : class, TBase
    {
        private readonly Action<TEvent> _callback;

        public CallbackHandler(Action<TEvent> callback)
        {
            // ReSharper disable once JoinNullCheckWithUsage
            if (callback is null)
            {
                throw new ArgumentNullException(nameof(callback));
            }

            _callback = callback;
        }

        public void OnEvent(TEvent @event)
        {
            _callback(@event);
        }
    }

    private class TypeState
    {
        public ulong LastId { get; set; }
    }

    protected class StorageValue
    {
        public object? Handler { get; set; }
    }
}