using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Models;
using System;

namespace RedShirt.Adventure.Utility.Events.UnitTests.Tests.General;

public class EventSubscriptionTests
{
    [Theory]
    [InlineData(1, typeof(EventSubscriptionTests))]
    [InlineData(2, typeof(IFooInheritor))]
    public void Test_Fields(ulong idNumber, Type type)
    {
        var subscription = new EventSubscription<IFoo>(null!, type, idNumber);
        Assert.Equal(idNumber, subscription.Id);
        Assert.Equal(type, subscription.Type);
    }

    [Theory]
    [InlineData(1, typeof(EventSubscriptionTests), true)]
    [InlineData(1, typeof(IFooInheritor), false)]
    [InlineData(2, typeof(IFooInheritor), true)]
    [InlineData(2, typeof(EventSubscriptionTests), false)]
    public void Test_Fields_And_Unsubscribe(ulong idNumber, Type type, bool unsubscribeResponse)
    {
        var bus = new Mock<IUnsubscribable<IFoo>>(MockBehavior.Strict);
        bus.Setup(b => b.Unsubscribe(It.IsAny<EventSubscription<IFoo>>()))
            .Returns(unsubscribeResponse);

        var subscription = new EventSubscription<IFoo>(bus.Object, type, idNumber);

        Assert.Equal(idNumber, subscription.Id);
        Assert.Equal(type, subscription.Type);

        Assert.Equal(unsubscribeResponse, subscription.Unsubscribe());
        bus.Verify(b => b.Unsubscribe(It.IsAny<EventSubscription<IFoo>>()), Times.Once);
        bus.Verify(b => b.Unsubscribe(subscription), Times.Once);
        bus.VerifyNoOtherCalls();
    }

    internal interface IFoo
    {
    }

    // ReSharper disable once MemberCanBePrivate.Global
    internal interface IFooInheritor : IFoo
    {
    }
}