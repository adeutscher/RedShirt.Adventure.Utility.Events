using RedShirt.Adventure.Utility.Events.Abstractions.General;

namespace RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;

public interface IDeferredEventRepository<TBase> : IBaseEventRepository<TBase>
{
    uint RunBatch(float maxDurationMs);
    uint RunUntilEmpty();
    void WaitForEvent();
}