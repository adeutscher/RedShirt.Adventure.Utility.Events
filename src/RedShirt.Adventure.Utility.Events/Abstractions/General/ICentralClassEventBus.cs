namespace RedShirt.Adventure.Utility.Events.Abstractions.General;

public interface ICentralClassEventBus<TBase>
    : ICentralEventBus<TBase>
{
    void Publish<TEvent>(TEvent @event) where TEvent : class, TBase;
}