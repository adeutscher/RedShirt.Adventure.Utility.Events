using RedShirt.Adventure.Utility.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using System;
using System.Linq;

namespace RedShirt.Adventure.Utility.Events.NonAsync.Rigid.Inline;

public class InlineRigidInheritanceEventBus<TBase> : InlineRigidNoInheritanceEventBus<TBase> where TBase : class
{
    public InlineRigidInheritanceEventBus(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }

    public override void Publish<TEvent>(TEvent @event)
    {
        base.Publish(@event);

        var eventType = typeof(TEvent);
        var ancestorSubscriptions =
            SubscriptionDictionaries.Where(kvp => kvp.Key != eventType && kvp.Key.IsAssignableFrom(eventType));

        foreach (var subscriptionList in ancestorSubscriptions)
        {
            // Create once in case we need to use dependency injection
            var handlerType = typeof(IEventHandler<>).MakeGenericType(subscriptionList.Key);

            foreach (var subscription in subscriptionList.Value.Values)
            {
                var handler = subscription.Handler ?? ServiceProvider.GetService(handlerType);

                if (handler is null)
                {
                    // still null
                    throw new InvalidOperationException(
                        $"Provider did not have a definition for {handlerType}");
                }

                // The generic type we select doesn't matter.
                // Just wanted to avoid hardcoding an "OnEvent" string that an IDE rename might not pick up on.
                var method = handler.GetType().GetMethod(nameof(IEventHandler<IUnsubscribable<TBase>>.OnEvent),
                    new[] {subscriptionList.Key});
                method.Invoke(handler, new object[] {@event});
            }
        }
    }
}