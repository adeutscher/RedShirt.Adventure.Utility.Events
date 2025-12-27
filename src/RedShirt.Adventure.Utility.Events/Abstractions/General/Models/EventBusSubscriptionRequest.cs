#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.Abstractions.General.Models;

public class EventBusSubscriptionRequest<TEvent>
{
    public Action<TEvent>? Callback { get; set; }
    public Func<TEvent, CancellationToken, Task>? AsyncCallback { get; set; }
    public bool DrawHandlerFromServiceProvider { get; set; }
    public bool DrawAsyncHandlerFromServiceProvider { get; set; }
    public IBusEventHandler<TEvent>? Handler { get; set; }
    public IAsyncBusEventHandler<TEvent>? AsyncHandler { get; set; }
}