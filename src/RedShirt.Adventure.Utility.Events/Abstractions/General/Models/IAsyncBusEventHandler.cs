using System.Threading;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.Abstractions.General.Models;

public interface IAsyncBusEventHandler<in T>
{
    Task OnEventAsync(T @event, CancellationToken cancellationToken = default);
}