using RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;

namespace RedShirt.Adventure.Utility.Events.Busses.Central;

public interface IInlineBranchStructEventBus<TBase> : IBranchSubscribable<TBase>, IInlineStructEventBus<TBase>;