using System;

namespace RedShirt.Adventure.Utility.Events.General;

public interface IEventBusErrorHandler
{
    void Handle(Type eventType, Exception exception);
}