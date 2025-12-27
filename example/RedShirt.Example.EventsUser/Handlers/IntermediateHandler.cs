using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Example.EventsUser.Events;

namespace RedShirt.Example.EventsUser.Handlers;

public class IntermediateHandler : IAsyncBusEventHandler<IIntermediateEvent>
{
    public Task OnEventAsync(IIntermediateEvent @event, CancellationToken cancellationToken = new())
    {
        return Console.Out.WriteLineAsync($"Intermediate Event: {@event.GetType().Name} handled by {GetType().Name}");
    }
}