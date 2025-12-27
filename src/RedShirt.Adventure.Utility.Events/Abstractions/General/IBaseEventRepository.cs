namespace RedShirt.Adventure.Utility.Events.Abstractions.General;

public interface IBaseEventRepository<TBase> : ISubscribable<TBase>
{
    void Enqueue(TBase @event);
}