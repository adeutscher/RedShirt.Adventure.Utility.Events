namespace RedShirt.Adventure.Utility.Events.Abstractions.General.Models;

public interface IBusEventHandler<T>
{
    void OnEvent(T @event);
}