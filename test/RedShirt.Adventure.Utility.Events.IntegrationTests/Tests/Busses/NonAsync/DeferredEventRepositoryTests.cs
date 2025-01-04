using RedShirt.Adventure.Utility.Events.Abstractions.General.Extensions;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Busses.NonAsync;
using RedShirt.Adventure.Utility.Events.General;

namespace RedShirt.Adventure.Utility.Events.IntegrationTests.Tests.Busses.NonAsync;

public class DeferredEventRepositoryTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Test_SubscribeAndEnqueue_Callback_Direct(uint value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new DeferredEventRepository<IFoo>(provider.Object, new NullEventBusHandler());

        var @event = new FooInheritor
        {
            A = value
        };

        var invocations = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var callback = new Action<FooInheritor>(a =>
        {
            Assert.Equal(value, a.A);
            invocations++;
        });

        var intValue = (int) value;

        Assert.Equal(0, invocations);
        var subscription = bus.Subscribe(callback);
        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        Assert.Equal(intValue, invocations);

        Assert.True(subscription.Unsubscribe());
        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        Assert.Equal(intValue, invocations);

        Assert.False(subscription.Unsubscribe());

        Assert.Equal(intValue, invocations);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Test_SubscribeAndEnqueue_Callback_Indirect(uint value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new DeferredEventRepository<IFoo>(provider.Object, new NullEventBusHandler());

        var @event = new FooInheritor
        {
            A = value
        };

        var intValue = (int) value;

        var invocations = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var callback = new Action<IFoo>(a =>
        {
            Assert.Equal(value, a.A);
            invocations++;
        });

        Assert.Equal(0, invocations);

        var subscription = bus.Subscribe(callback);
        Assert.Equal(0, invocations);
        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        Assert.Equal(intValue, invocations);

        Assert.True(subscription.Unsubscribe());
        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        Assert.Equal(intValue, invocations);

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Test_SubscribeAndEnqueue_Handler_Direct(uint value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new DeferredEventRepository<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IBusEventHandler<FooInheritor>>();

        var @event = new FooInheritor
        {
            A = value
        };

        var intValue = (int) value;
        var subscription = bus.Subscribe(handler.Object);
        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));

        Assert.False(subscription.Unsubscribe());

        Assert.Equal((uint) 0, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Test_SubscribeAndEnqueue_Handler_FromProvider_Direct(uint value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new DeferredEventRepository<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IBusEventHandler<FooInheritor>>();
        provider.Setup(p => p.GetService(typeof(IBusEventHandler<FooInheritor>)))
            .Returns(handler.Object);

        var @event = new FooInheritor
        {
            A = value
        };

        var intValue = (int) value;

        var subscription = bus.SubscribeHandlerFromProvider<FooInheritor, IFoo>();
        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(intValue));

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(intValue));

        Assert.False(subscription.Unsubscribe());

        Assert.Equal((uint) 0, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(intValue));
    }

    [Fact]
    public void Test_SubscribeAndEnqueue_Handler_FromProvider_Direct_NotFound()
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new DeferredEventRepository<IFoo>(provider.Object, new NullEventBusHandler());

        provider.Setup(p => p.GetService(typeof(IBusEventHandler<FooInheritor>)))
            .Returns(null!);

        var @event = new FooInheritor
        {
            A = 1
        };

        bus.Enqueue(@event);

        var subscription = bus.SubscribeHandlerFromProvider<FooInheritor, IFoo>();
        Assert.Throws<InvalidOperationException>(() => bus.RunUntilEmpty());
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.True(subscription.Unsubscribe());

        bus.Enqueue(@event);
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Test_SubscribeAndEnqueue_Handler_FromProvider_Indirect(uint value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new DeferredEventRepository<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IBusEventHandler<IFoo>>();
        provider.Setup(p => p.GetService(typeof(IBusEventHandler<IFoo>)))
            .Returns(handler.Object);

        var @event = new FooInheritor
        {
            A = value
        };

        var intValue = (int) value;

        var subscription = bus.SubscribeHandlerFromProvider<IFoo, IFoo>();
        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(intValue));

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(intValue));

        Assert.False(subscription.Unsubscribe());

        Assert.Equal((uint) 0, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(intValue));
    }

    [Fact]
    public void Test_SubscribeAndEnqueue_Handler_FromProvider_Indirect_NotFound()
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new DeferredEventRepository<IFoo>(provider.Object, new NullEventBusHandler());

        provider.Setup(p => p.GetService(typeof(IBusEventHandler<IFoo>)))
            .Returns(null!);

        var @event = new FooInheritor
        {
            A = 1
        };

        bus.Enqueue(@event);
        var subscription = bus.SubscribeHandlerFromProvider<IFoo, IFoo>();
        Assert.Throws<InvalidOperationException>(() => bus.RunUntilEmpty());
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.True(subscription.Unsubscribe());

        bus.Enqueue(@event);
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Test_SubscribeAndEnqueue_Handler_Indirect(uint value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new DeferredEventRepository<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IBusEventHandler<IFoo>>();

        var @event = new FooInheritor
        {
            A = value
        };

        var intValue = (int) value;
        var subscription = bus.Subscribe(handler.Object);
        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            bus.Enqueue(@event);
        }

        Assert.Equal(value, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));

        Assert.False(subscription.Unsubscribe());

        Assert.Equal((uint) 0, bus.RunUntilEmpty());
        handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(intValue));
        handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(intValue));
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public struct FooInheritor : IFoo
    {
        public uint A { get; init; }
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public interface IFoo
    {
        public uint A { get; }
    }
}