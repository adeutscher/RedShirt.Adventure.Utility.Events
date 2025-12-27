using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Example.EventsUser.Events;
using RedShirt.Example.EventsUser.Events.Root;

namespace RedShirt.Example.EventsUser.Handlers;

public class ChainEventHandler(ICentralStructEventBus<IDemoEvent> eventBus) : IAsyncBusEventHandler<ChainEvent>
{
    public Task OnEventAsync(ChainEvent @event, CancellationToken cancellationToken = new())
    {
        Console.Out.WriteLine($"Chain Event: {@event.GetType().Name} handled by {GetType().Name}");

        eventBus.Publish(new MadeToFailEvent());
        eventBus.Publish(new DualEvent
        {
            PassedValue = @event.Value
        });

        return Task.CompletedTask;
    }
}