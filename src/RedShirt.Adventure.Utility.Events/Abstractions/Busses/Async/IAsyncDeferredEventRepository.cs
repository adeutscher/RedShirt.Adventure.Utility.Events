using RedShirt.Adventure.Utility.Events.Abstractions.General;
using System.Threading;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.Abstractions.Busses.Async;

public interface IAsyncDeferredEventRepository<TBase> : IBaseEventRepository<TBase>
{
    Task<uint> RunBatchAsync(float maxDurationMs, CancellationToken cancellationToken = default);
    Task<uint> RunUntilEmptyAsync(CancellationToken cancellationToken = default);
    Task WaitForEventAsync(CancellationToken cancellationToken = default);
}