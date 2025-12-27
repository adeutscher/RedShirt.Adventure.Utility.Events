using RedShirt.Example.EventsUser.Events.Root;

namespace RedShirt.Example.EventsUser.Events;

/// <summary>
///     The handler for this event shall call a service via DependencyInjection.
/// </summary>
public struct ServiceEvent : IDemoEvent;