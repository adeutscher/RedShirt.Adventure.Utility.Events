using RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;

namespace RedShirt.Adventure.Utility.Events.Busses.Central;

public interface IDeferredBranchEventRepository<TBase> : IBranchSubscribable<TBase>, IDeferredEventRepository<TBase>;