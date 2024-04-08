using RedShirt.Adventure.Utility.Events.Abstractions.General;
using System;

namespace RedShirt.Adventure.Utility.Events.Busses.Central;

public interface IBranchSubscribable<TBase> : ISubscribable<TBase>
{
    bool HasSubscriptions(Type t);
}