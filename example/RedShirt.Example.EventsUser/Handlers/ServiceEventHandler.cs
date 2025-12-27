using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Example.EventsUser.Events;
using RedShirt.Example.EventsUser.Services;

namespace RedShirt.Example.EventsUser.Handlers;

public class ServiceEventHandler(IExampleService service) : IAsyncBusEventHandler<ServiceEvent>
{
    public Task OnEventAsync(ServiceEvent @event, CancellationToken cancellationToken = new())
    {
        return service.PrintAsync(cancellationToken);
    }
}