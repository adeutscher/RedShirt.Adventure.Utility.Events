using RedShirt.Example.EventsUser.Events.Root;

namespace RedShirt.Example.EventsUser.Events;

/// <summary>
///     An event whose handler shall run in the background
/// </summary>
public struct AsyncEvent : IDemoEvent;