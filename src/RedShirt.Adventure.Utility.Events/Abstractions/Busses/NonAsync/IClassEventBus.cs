using RedShirt.Adventure.Utility.Events.Abstractions.General;

namespace RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;

public interface IClassEventBus<TBase> : ISubscribable<TBase>
{
    void Publish<TEvent>(TEvent @event) where TEvent : class, TBase;
}

public interface IDeferredClassEventBus<TBase> : IClassEventBus<TBase>;

public interface IInlineClassEventBus<TBase> : IClassEventBus<TBase>;