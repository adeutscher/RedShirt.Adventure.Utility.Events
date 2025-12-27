using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Example.EventsUser.Events;

namespace RedShirt.Example.EventsUser.Handlers;

public class DualEventHandler : IAsyncBusEventHandler<DualEvent>, IBusEventHandler<DualEvent>
{
    public Task OnEventAsync(DualEvent @event, CancellationToken cancellationToken = new())
    {
        return Console.Out.WriteLineAsync($"Dual Event (handled async). Value: {@event.PassedValue}");
    }

    public void OnEvent(DualEvent @event)
    {
        Console.Out.WriteLine($"Dual Event (handled sync). Value: {@event.PassedValue}");
    }
}