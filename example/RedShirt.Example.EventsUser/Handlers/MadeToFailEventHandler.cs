using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Example.EventsUser.Events;
using RedShirt.Example.EventsUser.Exceptions;

namespace RedShirt.Example.EventsUser.Handlers;

public class MadeToFailEventHandler : IBusEventHandler<MadeToFailEvent>
{
    public void OnEvent(MadeToFailEvent @event)
    {
        // Demonstrate that we can throw an exception without bringing the whole program down.
        throw new LandmineException();
    }
}