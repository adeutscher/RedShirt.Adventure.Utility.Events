#nullable enable
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.General.Models;
using System;
using System.Collections.Generic;

namespace RedShirt.Adventure.Utility.Events.Busses.Async;

public abstract class BaseAsyncSubscribable<TBase> : ISubscribable<TBase>
{
    protected internal readonly Dictionary<Type, SortedDictionary<ulong, StorageValue>>
        SubscriptionDictionaries = new();

    protected internal readonly Dictionary<Type, TypeState> TypeStates = new();

    public IEventSubscription<TBase> SubmitSubscriptionRequest<TEvent>(
        EventBusSubscriptionRequest<TEvent> request)
        where TEvent : TBase
    {
        var handler = request.Handler;
        var methods = 0;

        if (request.Callback is not null)
        {
            methods++;
        }

        if (request.AsyncCallback is not null)
        {
            methods++;
        }

        if (request.Handler is not null)
        {
            methods++;
        }

        if (request.AsyncHandler is not null)
        {
            methods++;
        }

        if (request.DrawHandlerFromServiceProvider)
        {
            methods++;
        }

        if (request.DrawAsyncHandlerFromServiceProvider)
        {
            methods++;
        }

        switch (methods)
        {
            case > 1:
                throw new ArgumentException("Request cannot contain multiple execution options.");
            case 0:
                throw new ArgumentException("No execution option provided.");
        }

        var type = typeof(TEvent);
        if (!SubscriptionDictionaries.TryGetValue(type, out var typeSubscribers))
        {
            typeSubscribers = SubscriptionDictionaries[type] = new SortedDictionary<ulong, StorageValue>();
        }

        var storageValue = new StorageValue
        {
            AsyncCallback = request.AsyncCallback,
            Callback = request.Callback,
            AsyncHandler = request.AsyncHandler,
            Handler = handler,
            ProviderType = ProviderHandlerType.None
                           | (request.DrawHandlerFromServiceProvider
                               ? ProviderHandlerType.NonAsync
                               : ProviderHandlerType.None)
                           | (request.DrawAsyncHandlerFromServiceProvider
                               ? ProviderHandlerType.Async
                               : ProviderHandlerType.None
                           )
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

    protected internal class TypeState
    {
        public ulong LastId { get; set; }
    }

    protected internal class StorageValue
    {
        public object? Callback { get; set; }
        public object? AsyncCallback { get; set; }
        public object? Handler { get; set; }
        public object? AsyncHandler { get; set; }

        public ProviderHandlerType ProviderType { get; set; }
    }

    [Flags]
    protected internal enum ProviderHandlerType : byte
    {
        None,
        NonAsync,
        Async
    }
}