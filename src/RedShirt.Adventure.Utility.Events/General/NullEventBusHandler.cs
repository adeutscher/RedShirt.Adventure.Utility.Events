using System;

namespace RedShirt.Adventure.Utility.Events.General;

public class NullEventBusHandler : IEventBusErrorHandler
{
    public void Handle(Type eventType, Exception exception)
    {
        // pass
    }
}