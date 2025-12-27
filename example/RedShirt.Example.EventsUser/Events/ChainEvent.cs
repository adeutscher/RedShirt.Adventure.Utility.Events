using RedShirt.Example.EventsUser.Events.Root;

namespace RedShirt.Example.EventsUser.Events;

/// <summary>
///     An event whose handler shall invoke another event.
/// </summary>
public struct ChainEvent : IDemoEvent
{
    /// <summary>
    ///     A value to be passed along
    /// </summary>
    public int Value { get; set; }
}