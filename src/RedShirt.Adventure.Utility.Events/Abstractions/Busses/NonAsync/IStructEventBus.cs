using RedShirt.Adventure.Utility.Events.Abstractions.General;

namespace RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;

public interface IStructEventBus<TBase> : ISubscribable<TBase>
{
    void Publish<TEvent>(TEvent @event) where TEvent : struct, TBase;
}

public interface IDeferredStructEventBus<TBase> : IStructEventBus<TBase>;

public interface IInlineStructEventBus<TBase> : IStructEventBus<TBase>;