using RedShirt.Adventure.Utility.Events.Abstractions.Busses.Async;

namespace RedShirt.Adventure.Utility.Events.Busses.Central;

public interface IAsyncDeferredBranchEventRepository<TBase> : IBranchSubscribable<TBase>,
    IAsyncDeferredEventRepository<TBase>;