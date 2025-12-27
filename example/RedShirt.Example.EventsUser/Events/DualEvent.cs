using RedShirt.Example.EventsUser.Events.Root;

namespace RedShirt.Example.EventsUser.Events;

/// <summary>
///     A event with two event handlers: One for the foreground and one for the background.
/// </summary>
public struct DualEvent : IDemoEvent
{
    /// <summary>
    ///     A value passed through this event
    /// </summary>
    public int PassedValue { get; set; }
}