using RedShirt.Adventure.Utility.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Abstractions.NonAsync.Extensions;
using RedShirt.Adventure.Utility.Events.Abstractions.NonAsync.Models;
using RedShirt.Adventure.Utility.Events.Models;
using RedShirt.Adventure.Utility.Events.NonAsync.Rigid.Inline;
using System;

namespace RedShirt.Adventure.Utility.Events.UnitTests.Tests.NonAsync.Inline.Rigid;

public class InlineRigidNoInheritanceEventBusTests
{
    [Fact]
    public void TestSubscribeProviderAndPublish()
    {
        var expected = new Mock<IFoo>();

        var fooHandler = new Mock<IEventHandler<IFoo>>();
        var request = new RigidSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = true
        };

        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        provider.Setup(s => s.GetService(typeof(IEventHandler<IFoo>)))
            .Returns(fooHandler.Object);

        var bus = new InlineRigidNoInheritanceEventBus<IFoo>(provider.Object);

        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);

        //
        for (var i = 1; i <= 5; i++)
        {
            bus.Publish(expected.Object);
            fooHandler.Verify(f => f.OnEvent(It.IsAny<IFoo>()), Times.Exactly(i));
            fooHandler.Verify(f => f.OnEvent(expected.Object), Times.Exactly(i));
            provider.Verify(s => s.GetService(It.IsAny<Type>()), Times.Exactly(i));
        }

        fooHandler.VerifyNoOtherCalls();
    }

    [Fact]
    public void TestSubscribeProviderAndPublish_Exception()
    {
        var expected = new Mock<IFoo>();

        var request = new RigidSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = true
        };

        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        provider.Setup(s => s.GetService(typeof(IEventHandler<IFoo>)))
            .Returns(null);

        var bus = new InlineRigidNoInheritanceEventBus<IFoo>(provider.Object);

        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);

        var exception = Assert.Throws<InvalidOperationException>(() => bus.Publish(expected.Object));
        Assert.Contains("definition", exception.Message);

        provider.Verify(s => s.GetService(It.IsAny<Type>()), Times.Exactly(1));
        provider.VerifyNoOtherCalls();
    }

    [Fact]
    public void Test_CallbackHandler_NullCallback()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new InlineRigidNoInheritanceEventBus<IFoo>.CallbackHandler<IFoo>(null!));
    }

    [Fact]
    public void Test_Exception_Subscribe_CallbackHandler()
    {
        byte callbackExecutions = 0;
        var callback = new Action<IFoo>(_ => { callbackExecutions++; });

        var handler = new Mock<IEventHandler<IFoo>>();

        var bus = new InlineRigidNoInheritanceEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new RigidSubscriptionRequest<IFoo>
        {
            Callback = callback,
            Handler = handler.Object
        }));

        Assert.Equal(0, callbackExecutions);
        callback(null!);
        Assert.Equal(1, callbackExecutions);
    }

    [Fact]
    public void Test_Exception_Subscribe_CallbackProvider()
    {
        byte callbackExecutions = 0;
        var callback = new Action<IFoo>(_ => { callbackExecutions++; });

        var bus = new InlineRigidNoInheritanceEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new RigidSubscriptionRequest<IFoo>
        {
            Callback = callback,
            DrawHandlerFromServiceProvider = true
        }));

        Assert.Equal(0, callbackExecutions);
        callback(null!);
        Assert.Equal(1, callbackExecutions);
    }

    [Fact]
    public void Test_Exception_Subscribe_HandlerProvider()
    {
        var handler = new Mock<IEventHandler<IFoo>>();

        var bus = new InlineRigidNoInheritanceEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new RigidSubscriptionRequest<IFoo>
        {
            Handler = handler.Object,
            DrawHandlerFromServiceProvider = true
        }));
    }

    [Fact]
    public void Test_Exception_Subscribe_None()
    {
        var bus = new InlineRigidNoInheritanceEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new RigidSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = false
        }));
    }

    [Fact]
    public void Test_Exception_Subscribe_Triple()
    {
        byte callbackExecutions = 0;
        var callback = new Action<IFoo>(_ => { callbackExecutions++; });

        var handler = new Mock<IEventHandler<IFoo>>();

        var bus = new InlineRigidNoInheritanceEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new RigidSubscriptionRequest<IFoo>
        {
            Callback = callback,
            Handler = handler.Object,
            DrawHandlerFromServiceProvider = true
        }));

        Assert.Equal(0, callbackExecutions);
        callback(null!);
        Assert.Equal(1, callbackExecutions);
    }

    [Fact]
    public void Test_Publish_NoSubscription()
    {
        var bus = new InlineRigidNoInheritanceEventBus<IFoo>(null!);
        bus.Publish(new Mock<IFoo>().Object);
    }

    [Fact]
    public void Test_Subscribe_Inheritor_Via_Instance_Then_Unsubscribe()
    {
        var mockHandler = new Mock<IEventHandler<IFoo>>();
        var mockHandlerInheritor = new Mock<IEventHandler<IFooInheritor>>();
        var mockProvider = new Mock<IServiceProvider>();

        var simpleEventBus = new InlineRigidNoInheritanceEventBus<IFoo>(mockProvider.Object);
        var redHerringSubscription = simpleEventBus.Subscribe(mockHandler.Object);

        var mockInheritor = new Mock<IFooInheritor>();

        var subscription = simpleEventBus.Subscribe(mockHandlerInheritor.Object);

        const int countTries = 5;
        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockInheritor.Object);
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Never);
            mockHandlerInheritor.Verify(mh => mh.OnEvent(It.IsAny<IFooInheritor>()), Times.Exactly(i));
            mockHandlerInheritor.Verify(mh => mh.OnEvent(mockInheritor.Object), Times.Exactly(i));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }

        Assert.True(simpleEventBus.Unsubscribe(subscription));

        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockInheritor.Object);
            // Amount should not increment
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Never);
            mockHandlerInheritor.Verify(mh => mh.OnEvent(It.IsAny<IFooInheritor>()), Times.Exactly(countTries));
            mockHandlerInheritor.Verify(mh => mh.OnEvent(mockInheritor.Object), Times.Exactly(countTries));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }

        Assert.True(simpleEventBus.Unsubscribe(redHerringSubscription));
        Assert.False(simpleEventBus.Unsubscribe(subscription));

        // One more time, because why not
        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockInheritor.Object);
            // Amount should not increment
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Never);
            mockHandlerInheritor.Verify(mh => mh.OnEvent(It.IsAny<IFooInheritor>()), Times.Exactly(countTries));
            mockHandlerInheritor.Verify(mh => mh.OnEvent(mockInheritor.Object), Times.Exactly(countTries));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }
    }

    [Fact]
    public void Test_Subscribe_Via_Callback()
    {
        var mockEvent = new Mock<IFoo>();
        var mockHandler = new Mock<IEventHandler<IFoo>>();
        var mockProvider = new Mock<IServiceProvider>();
        mockProvider.Setup(mp => mp.GetService(typeof(IEventHandler<IFoo>)))
            .Returns(mockHandler.Object);

        var simpleEventBus = new InlineRigidNoInheritanceEventBus<IFoo>(mockProvider.Object);

        var callbackExecutionCount = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var callback = new Action<IFoo>(foo =>
        {
            Assert.NotNull(foo);
            Assert.Same(mockEvent.Object, foo);
            callbackExecutionCount++;
        });

        simpleEventBus.Subscribe(callback);

        const int countTries = 5;
        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockEvent.Object);
            Assert.Equal(i, callbackExecutionCount);
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }
    }

    [Fact]
    public void Test_Subscribe_Via_Instance()
    {
        var mockEvent = new Mock<IFoo>();
        var mockHandler = new Mock<IEventHandler<IFoo>>();
        var mockProvider = new Mock<IServiceProvider>();

        var simpleEventBus = new InlineRigidNoInheritanceEventBus<IFoo>(mockProvider.Object);
        simpleEventBus.Subscribe(mockHandler.Object);

        const int countTries = 5;
        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockEvent.Object);
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(i));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(i));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }
    }

    [Fact]
    public void Test_Subscribe_Via_Instance_Then_Unsubscribe()
    {
        var mockEvent = new Mock<IFoo>();
        var mockHandler = new Mock<IEventHandler<IFoo>>();
        var mockProvider = new Mock<IServiceProvider>();

        var simpleEventBus = new InlineRigidNoInheritanceEventBus<IFoo>(mockProvider.Object);
        var subscription = simpleEventBus.Subscribe(mockHandler.Object);

        const int countTries = 5;
        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockEvent.Object);
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(i));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(i));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }

        Assert.True(simpleEventBus.Unsubscribe(subscription));

        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockEvent.Object);
            // Amount should not increment
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(countTries));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(countTries));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }

        Assert.False(simpleEventBus.Unsubscribe(subscription));

        // One more time, because why not
        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockEvent.Object);
            // Amount should not increment
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(countTries));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(countTries));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }
    }

    [Fact]
    public void Test_Subscribe_Via_Instance_Then_Unsubscribe_PlusFakeBusTest()
    {
        var mockEvent = new Mock<IFoo>();
        var mockHandler = new Mock<IEventHandler<IFoo>>();
        var mockProvider = new Mock<IServiceProvider>();

        var rigidBus = new InlineRigidNoInheritanceEventBus<IFoo>(mockProvider.Object);
        var subscription = rigidBus.Subscribe(mockHandler.Object);

        // Try to unsubscribe from another bus using our subscription
        var rigidBus2 = new InlineRigidNoInheritanceEventBus<IFoo>(mockProvider.Object);
        Assert.False(rigidBus2.Unsubscribe(subscription));

        const int countTries = 5;
        for (var i = 1; i <= countTries; i++)
        {
            rigidBus.Publish(mockEvent.Object);
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(i));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(i));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }

        Assert.True(rigidBus.Unsubscribe(subscription));

        for (var i = 1; i <= countTries; i++)
        {
            rigidBus.Publish(mockEvent.Object);
            // Amount should not increment
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(countTries));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(countTries));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }

        Assert.False(rigidBus.Unsubscribe(subscription));

        // One more time, because why not
        for (var i = 1; i <= countTries; i++)
        {
            rigidBus.Publish(mockEvent.Object);
            // Amount should not increment
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(countTries));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(countTries));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }
    }

    [Fact]
    public void Test_Subscribe_Via_Instance_Then_Unsubscribe_Via_Subscription()
    {
        var mockEvent = new Mock<IFoo>();
        var mockHandler = new Mock<IEventHandler<IFoo>>();
        var mockProvider = new Mock<IServiceProvider>();

        var simpleEventBus = new InlineRigidNoInheritanceEventBus<IFoo>(mockProvider.Object);
        var subscription = simpleEventBus.Subscribe(mockHandler.Object);

        const int countTries = 5;
        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockEvent.Object);
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(i));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(i));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockEvent.Object);
            // Amount should not increment
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(countTries));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(countTries));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }

        Assert.False(subscription.Unsubscribe());

        // One more time, because why not
        for (var i = 1; i <= countTries; i++)
        {
            simpleEventBus.Publish(mockEvent.Object);
            // Amount should not increment
            mockHandler.Verify(mh => mh.OnEvent(It.IsAny<IFoo>()), Times.Exactly(countTries));
            mockHandler.Verify(mh => mh.OnEvent(mockEvent.Object), Times.Exactly(countTries));
            mockProvider.Verify(mp => mp.GetService(It.IsAny<Type>()), Times.Never);
        }
    }

    [Fact]
    public void Test_Unsubscribe_NoSubscription()
    {
        var bus = new InlineRigidNoInheritanceEventBus<IFoo>(null!);
        Assert.False(bus.Unsubscribe(new EventSubscription<IFoo>(null!, typeof(IFoo), 1234)));
    }

    /// <summary>
    ///     Empty interface that shall be the base of events for this bus.
    /// </summary>
    // ReSharper disable once MemberCanBePrivate.Global
    public interface IFoo
    {
    }

    /// <summary>
    ///     Empty interface that inherits from IFoo.
    ///     Messages sent to this inheritor shall not send to IFoo, by design.
    ///     A different implementation of the message bus should be used if that is necessary.
    /// </summary>
    // ReSharper disable once MemberCanBePrivate.Global
    public interface IFooInheritor : IFoo
    {
    }
}