using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("RedShirt.Adventure.Utility.Events.Models")]

namespace RedShirt.Adventure.Utility.Events.Models;

internal sealed class EventSubscription<TBase> : IEventSubscription<TBase> where TBase : class
{
    private readonly IUnsubscribable<TBase> _bus;
    public object BusObjectReference => _bus;

    public Type Type { get; }
    public ulong Id { get; }

    internal EventSubscription(IUnsubscribable<TBase> bus, Type type, ulong id)
    {
        _bus = bus;
        Id = id;
        Type = type;
    }

    public bool Unsubscribe()
    {
        return _bus.Unsubscribe(this);
    }
}