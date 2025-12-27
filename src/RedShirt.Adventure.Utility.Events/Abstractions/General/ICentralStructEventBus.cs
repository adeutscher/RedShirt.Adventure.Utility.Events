namespace RedShirt.Adventure.Utility.Events.Abstractions.General;

public interface ICentralStructEventBus<TBase>
    : ICentralEventBus<TBase>
{
    void Publish<TEvent>(TEvent @event) where TEvent : struct, TBase;
}