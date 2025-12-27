using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("RedShirt.Adventure.Utility.Events.Abstractions.UnitTests")]

namespace RedShirt.Adventure.Utility.Events.Abstractions.General.Models;

public interface IEventSubscription<TBase>
{
    bool Unsubscribe();
}