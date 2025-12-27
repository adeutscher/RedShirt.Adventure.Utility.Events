using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Example.EventsUser.Events;

namespace RedShirt.Example.EventsUser.Handlers;

public class SyncEventHandler : IBusEventHandler<SyncEvent>
{
    public void OnEvent(SyncEvent @event)
    {
        Console.Out.WriteLine($"Sync Event: {@event.GetType().Name} handled by {GetType().Name}");
    }
}