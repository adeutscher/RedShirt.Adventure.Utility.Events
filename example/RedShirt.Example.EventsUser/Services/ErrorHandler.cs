using RedShirt.Adventure.Utility.Events.General;

namespace RedShirt.Example.EventsUser.Services;

public class ErrorHandler : IEventBusErrorHandler
{
    public void Handle(Type eventType, Exception exception)
    {
        Console.Error.WriteLine($"Error handling {eventType}: {exception.Message}");
    }
}