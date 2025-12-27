using RedShirt.Adventure.Utility.Events.Abstractions.General.Extensions;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Busses.Async.Struct;
using RedShirt.Adventure.Utility.Events.General;

namespace RedShirt.Adventure.Utility.Events.IntegrationTests.Tests.Busses.Async;

public class AsyncInlineStructEventBusTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_AsyncCallback_Direct(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var @event = new FooInheritor
        {
            A = value
        };

        var invocations = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var callback = new Func<FooInheritor, CancellationToken, Task>((a, _) =>
        {
            Assert.Equal(value, a.A);
            invocations++;
            return Task.CompletedTask;
        });

        Assert.Equal(0, invocations);
        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        Assert.Equal(0, invocations);
        var subscription = bus.Subscribe(callback);
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            Assert.Equal(i, invocations);
        }

        Assert.True(subscription.Unsubscribe());
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            Assert.Equal(value, invocations);
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_AsyncCallback_Indirect(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var @event = new FooInheritor
        {
            A = value
        };

        var invocations = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var callback = new Func<IFoo, CancellationToken, Task>((a, _) =>
        {
            Assert.Equal(value, a.A);
            invocations++;
            return Task.CompletedTask;
        });

        Assert.Equal(0, invocations);
        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        Assert.Equal(0, invocations);
        var subscription = bus.Subscribe(callback);
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            Assert.Equal(i, invocations);
        }

        Assert.True(subscription.Unsubscribe());
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            Assert.Equal(value, invocations);
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_AsyncHandler_Direct(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IAsyncBusEventHandler<FooInheritor>>();

        var @event = new FooInheritor
        {
            A = value
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        var subscription = bus.Subscribe(handler.Object);
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEventAsync(It.IsAny<FooInheritor>(), It.IsAny<CancellationToken>()),
                Times.Exactly(i));
            handler.Verify(a => a.OnEventAsync(It.Is<FooInheritor>(f => f.A == value), It.IsAny<CancellationToken>()),
                Times.Exactly(i));
        }

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEventAsync(It.IsAny<FooInheritor>(), It.IsAny<CancellationToken>()),
                Times.Exactly(value));
            handler.Verify(a => a.OnEventAsync(It.Is<FooInheritor>(f => f.A == value), It.IsAny<CancellationToken>()),
                Times.Exactly(value));
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_AsyncHandler_FromProvider_Direct(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IAsyncBusEventHandler<FooInheritor>>();
        provider.Setup(p => p.GetService(typeof(IAsyncBusEventHandler<FooInheritor>)))
            .Returns(handler.Object);

        var @event = new FooInheritor
        {
            A = value
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        var subscription = bus.SubscribeAsyncHandlerFromProvider<FooInheritor, IFoo>();
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEventAsync(It.IsAny<FooInheritor>(), It.IsAny<CancellationToken>()),
                Times.Exactly(i));
            handler.Verify(a => a.OnEventAsync(It.Is<FooInheritor>(f => f.A == value), It.IsAny<CancellationToken>()),
                Times.Exactly(i));
            provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(i));
        }

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEventAsync(It.IsAny<FooInheritor>(), It.IsAny<CancellationToken>()),
                Times.Exactly(value));
            handler.Verify(a => a.OnEventAsync(It.Is<FooInheritor>(f => f.A == value), It.IsAny<CancellationToken>()),
                Times.Exactly(value));
            provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(value));
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Fact]
    public async Task Test_SubscribeAndPublish_AsyncHandler_FromProvider_Direct_NotFound()
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        provider.Setup(p => p.GetService(typeof(IAsyncBusEventHandler<FooInheritor>)))
            .Returns(null!);

        var @event = new FooInheritor
        {
            A = 1
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);

        var subscription = bus.SubscribeAsyncHandlerFromProvider<FooInheritor, IFoo>();
        await Assert.ThrowsAsync<InvalidOperationException>(() => bus.PublishAsync(@event, TestContext.Current.CancellationToken));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.True(subscription.Unsubscribe());

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_AsyncHandler_FromProvider_Indirect(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IAsyncBusEventHandler<IFoo>>();
        provider.Setup(p => p.GetService(typeof(IAsyncBusEventHandler<IFoo>)))
            .Returns(handler.Object);

        var @event = new FooInheritor
        {
            A = value
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);

        var subscription = bus.SubscribeAsyncHandlerFromProvider<IFoo, IFoo>();
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEventAsync(It.IsAny<IFoo>(), It.IsAny<CancellationToken>()), Times.Exactly(i));
            handler.Verify(a => a.OnEventAsync(It.Is<IFoo>(f => f.A == value), It.IsAny<CancellationToken>()),
                Times.Exactly(i));
            provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(i));
        }

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEventAsync(It.IsAny<IFoo>(), It.IsAny<CancellationToken>()), Times.Exactly(value));
            handler.Verify(a => a.OnEventAsync(It.Is<IFoo>(f => f.A == value), It.IsAny<CancellationToken>()),
                Times.Exactly(value));
            provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(value));
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Fact]
    public async Task Test_SubscribeAndPublish_AsyncHandler_FromProvider_Indirect_NotFound()
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        provider.Setup(p => p.GetService(typeof(IAsyncBusEventHandler<IFoo>)))
            .Returns(null!);

        var @event = new FooInheritor
        {
            A = 1
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);

        var subscription = bus.SubscribeAsyncHandlerFromProvider<IFoo, IFoo>();
        await Assert.ThrowsAsync<InvalidOperationException>(() => bus.PublishAsync(@event, TestContext.Current.CancellationToken));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.True(subscription.Unsubscribe());

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_AsyncHandler_Indirect(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IAsyncBusEventHandler<IFoo>>();

        var @event = new FooInheritor
        {
            A = value
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);

        var subscription = bus.Subscribe(handler.Object);
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEventAsync(It.IsAny<IFoo>(), It.IsAny<CancellationToken>()), Times.Exactly(i));
            handler.Verify(a => a.OnEventAsync(It.Is<IFoo>(f => f.A == value), It.IsAny<CancellationToken>()),
                Times.Exactly(i));
        }

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEventAsync(It.IsAny<IFoo>(), It.IsAny<CancellationToken>()), Times.Exactly(value));
            handler.Verify(a => a.OnEventAsync(It.Is<IFoo>(f => f.A == value), It.IsAny<CancellationToken>()),
                Times.Exactly(value));
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_Callback_Direct(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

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

        Assert.Equal(0, invocations);
        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        Assert.Equal(0, invocations);
        var subscription = bus.Subscribe(callback);
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            Assert.Equal(i, invocations);
        }

        Assert.True(subscription.Unsubscribe());
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            Assert.Equal(value, invocations);
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_Callback_Indirect(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var @event = new FooInheritor
        {
            A = value
        };

        var invocations = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var callback = new Action<IFoo>(a =>
        {
            Assert.Equal(value, a.A);
            invocations++;
        });

        Assert.Equal(0, invocations);
        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        Assert.Equal(0, invocations);
        var subscription = bus.Subscribe(callback);
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            Assert.Equal(i, invocations);
        }

        Assert.True(subscription.Unsubscribe());
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            Assert.Equal(value, invocations);
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_Handler_Direct(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IBusEventHandler<FooInheritor>>();

        var @event = new FooInheritor
        {
            A = value
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        var subscription = bus.Subscribe(handler.Object);
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(i));
            handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(i));
        }

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(value));
            handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(value));
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_Handler_FromProvider_Direct(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IBusEventHandler<FooInheritor>>();
        provider.Setup(p => p.GetService(typeof(IBusEventHandler<FooInheritor>)))
            .Returns(handler.Object);

        var @event = new FooInheritor
        {
            A = value
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        var subscription = bus.SubscribeHandlerFromProvider<FooInheritor, IFoo>();
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(i));
            handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(i));
            provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(i));
        }

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEvent(It.IsAny<FooInheritor>()), Times.Exactly(value));
            handler.Verify(a => a.OnEvent(It.Is<FooInheritor>(f => f.A == value)), Times.Exactly(value));
            provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(value));
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Fact]
    public async Task Test_SubscribeAndPublish_Handler_FromProvider_Direct_NotFound()
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        provider.Setup(p => p.GetService(typeof(IBusEventHandler<FooInheritor>)))
            .Returns(null!);

        var @event = new FooInheritor
        {
            A = 1
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);

        var subscription = bus.SubscribeHandlerFromProvider<FooInheritor, IFoo>();
        await Assert.ThrowsAsync<InvalidOperationException>(() => bus.PublishAsync(@event, TestContext.Current.CancellationToken));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.True(subscription.Unsubscribe());

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_Handler_FromProvider_Indirect(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IBusEventHandler<IFoo>>();
        provider.Setup(p => p.GetService(typeof(IBusEventHandler<IFoo>)))
            .Returns(handler.Object);

        var @event = new FooInheritor
        {
            A = value
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);

        var subscription = bus.SubscribeHandlerFromProvider<IFoo, IFoo>();
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEvent(It.IsAny<IFoo>()), Times.Exactly(i));
            handler.Verify(a => a.OnEvent(It.Is<IFoo>(f => f.A == value)), Times.Exactly(i));
            provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(i));
        }

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEvent(It.IsAny<IFoo>()), Times.Exactly(value));
            handler.Verify(a => a.OnEvent(It.Is<IFoo>(f => f.A == value)), Times.Exactly(value));
            provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(value));
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Fact]
    public async Task Test_SubscribeAndPublish_Handler_FromProvider_Indirect_NotFound()
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        provider.Setup(p => p.GetService(typeof(IBusEventHandler<IFoo>)))
            .Returns(null!);

        var @event = new FooInheritor
        {
            A = 1
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);

        var subscription = bus.SubscribeHandlerFromProvider<IFoo, IFoo>();
        await Assert.ThrowsAsync<InvalidOperationException>(() => bus.PublishAsync(@event, TestContext.Current.CancellationToken));
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.True(subscription.Unsubscribe());

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        provider.Verify(p => p.GetService(It.IsAny<Type>()), Times.Exactly(1));

        Assert.False(subscription.Unsubscribe());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Test_SubscribeAndPublish_Handler_Indirect(int value)
    {
        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        var bus = new AsyncInlineStructEventBus<IFoo>(provider.Object, new NullEventBusHandler());

        var handler = new Mock<IBusEventHandler<IFoo>>();

        var @event = new FooInheritor
        {
            A = value
        };

        await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
        var subscription = bus.Subscribe(handler.Object);
        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEvent(It.IsAny<IFoo>()), Times.Exactly(i));
            handler.Verify(a => a.OnEvent(It.Is<IFoo>(f => f.A == value)), Times.Exactly(i));
        }

        Assert.True(subscription.Unsubscribe());

        for (var i = 1; i <= value; i++)
        {
            await bus.PublishAsync(@event, TestContext.Current.CancellationToken);
            handler.Verify(a => a.OnEvent(It.IsAny<IFoo>()), Times.Exactly(value));
            handler.Verify(a => a.OnEvent(It.Is<IFoo>(f => f.A == value)), Times.Exactly(value));
        }

        Assert.False(subscription.Unsubscribe());
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public struct FooInheritor : IFoo
    {
        public int A { get; set; }
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public interface IFoo
    {
        public int A { get; }
    }
}