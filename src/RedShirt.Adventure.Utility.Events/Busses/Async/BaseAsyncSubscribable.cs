#nullable enable
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Busses.Central;
using RedShirt.Adventure.Utility.Events.General.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RedShirt.Adventure.Utility.Events.Busses.Async;

public abstract class BaseAsyncSubscribable<TBase> : IBranchSubscribable<TBase>
{
    internal readonly Dictionary<Type, List<StorageValue>> CacheSubscriptions = new();

    protected internal readonly Dictionary<Type, SortedDictionary<ulong, StorageValue>>
        SubscriptionDictionaries = new();

    protected internal readonly Dictionary<Type, TypeState> TypeStates = new();

    internal Dictionary<Type, bool> CacheHasSubscriptions = new();

    private void FlushCachesForType(Type type)
    {
        var kvpItemsHasSubscriptions = CacheHasSubscriptions
            .Where(kvp => type.IsAssignableFrom(kvp.Key))
            .ToList();
        foreach (var kvp in kvpItemsHasSubscriptions)
        {
            CacheHasSubscriptions.Remove(kvp.Key);
        }

        var kvpItemsSubscriptions = CacheSubscriptions
            .Where(kvp => type.IsAssignableFrom(kvp.Key))
            .ToList();
        foreach (var kvp in kvpItemsSubscriptions)
        {
            CacheSubscriptions.Remove(kvp.Key);
        }
    }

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
        FlushCachesForType(type);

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
            SubjectType = type,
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

    public bool HasSubscriptions(Type type)
    {
        if (CacheHasSubscriptions.TryGetValue(type, out var hasSubscriptions))
        {
            return hasSubscriptions;
        }

        var response = GetSubscriptions(type).Any();
        CacheHasSubscriptions[type] = response;
        return response;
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

        if (result)
        {
            FlushCachesForType(subscriptionCast.Type);
        }

        return result;
    }

    internal IEnumerable<StorageValue> GetSubscriptions(Type type)
    {
        #region Get all subscriptions

        var ancestorSubscriptions =
            SubscriptionDictionaries
                .Where(kvp =>
                    kvp.Key.IsAssignableFrom(type)
                );

        foreach (var subscriptionList in ancestorSubscriptions)
        {
            // ReSharper disable once ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
            foreach (var subscription in subscriptionList.Value.Values)
            {
                yield return subscription;
            }
        }

        #endregion // Get all subscriptions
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
        public Type SubjectType { get; set; }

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