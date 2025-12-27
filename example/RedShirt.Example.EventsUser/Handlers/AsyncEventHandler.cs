using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Example.EventsUser.Events;

namespace RedShirt.Example.EventsUser.Handlers;

public class AsyncEventHandler : IAsyncBusEventHandler<AsyncEvent>
{
    public Task OnEventAsync(AsyncEvent @event, CancellationToken cancellationToken = new())
    {
        return Console.Out.WriteLineAsync($"Async Event: {@event.GetType().Name} handled by {GetType().Name}");
    }
}