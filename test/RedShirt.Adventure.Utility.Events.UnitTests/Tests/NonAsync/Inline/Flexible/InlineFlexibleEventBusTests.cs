using RedShirt.Adventure.Utility.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Abstractions.NonAsync.Models;
using RedShirt.Adventure.Utility.Events.Models;
using RedShirt.Adventure.Utility.Events.NonAsync.Flexible.Inline.Services;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]

namespace RedShirt.Adventure.Utility.Events.UnitTests.Tests.NonAsync.Inline.Flexible;

public class InlineFlexibleEventBusTests
{
    [Fact]
    public void TestSubscribeCallback_Direct()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var isExecuted = false;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var action = new Action<IFoo>(a =>
        {
            Assert.Null(a);
            isExecuted = true;
        });
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Callback = action
        };

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.False(isExecuted);

        action(null!); // Coverage thing 
        Assert.True(isExecuted);
    }

    [Fact]
    public void TestSubscribeCallback_Indirect()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var isExecuted = false;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var action = new Action<IFoo>(a =>
        {
            Assert.Null(a);
            isExecuted = true;
        });
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Callback = action,
            ReceiveInheritorEvents = true
        };

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.False(isExecuted);

        action(null!); // Coverage thing 
        Assert.True(isExecuted);
    }

    [Fact]
    public void TestSubscribeHandler_Direct()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var expected = new Mock<IFoo>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Handler = fooHandler
        };

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);
    }

    [Fact]
    public void TestSubscribeHandler_Indirect()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var expected = new Mock<IFooInheritor>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Handler = fooHandler,
            ReceiveInheritorEvents = true
        };

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);
    }

    [Fact]
    public void TestSubscribeProviderAndPublish_Direct()
    {
        var expected = new Mock<IFoo>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = true
        };

        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        provider.Setup(s => s.GetService(typeof(IEventHandler<IFoo>)))
            .Returns(fooHandler);

        var bus = new InlineFlexibleEventBus<IFoo>(provider.Object);

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        //
        for (var i = 1; i <= 5; i++)
        {
            bus.Publish(expected.Object);
            Assert.Equal(i, fooHandler.ExecutionCount);
            provider.Verify(s => s.GetService(It.IsAny<Type>()), Times.Exactly(i));
        }
    }

    [Fact]
    public void TestSubscribeProviderAndPublish_Indirect()
    {
        var expected = new Mock<IFooInheritor>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = true,
            ReceiveInheritorEvents = true
        };

        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        provider.Setup(s => s.GetService(typeof(IEventHandler<IFoo>)))
            .Returns(fooHandler);

        var bus = new InlineFlexibleEventBus<IFoo>(provider.Object);

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        //
        for (var i = 1; i <= 5; i++)
        {
            bus.Publish(expected.Object);
            Assert.Equal(i, fooHandler.ExecutionCount);
            provider.Verify(s => s.GetService(It.IsAny<Type>()), Times.Exactly(i));
        }
    }

    [Fact]
    public void TestSubscribeProvider_Direct()
    {
        var expected = new Mock<IFoo>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = true
        };

        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        provider.Setup(s => s.GetService(fooHandler.GetType()))
            .Returns(fooHandler);

        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        //provider.Verify(s => s.GetService(It.IsAny<Type>()), Times.Once);
    }

    [Fact]
    public void TestSubscribeProvider_Indirect()
    {
        var expected = new Mock<IFooInheritor>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = true
        };

        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        provider.Setup(s => s.GetService(fooHandler.GetType()))
            .Returns(fooHandler);

        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        provider.Verify(s => s.GetService(It.IsAny<Type>()), Times.Never);
    }

    [Fact]
    public void Test_Exception_PublishProviderNotFound_Direct()
    {
        var expected = new Mock<IFoo>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = true
        };

        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        provider.Setup(s => s.GetService(typeof(IEventHandler<IFoo>)))
            .Returns(null);

        var bus = new InlineFlexibleEventBus<IFoo>(provider.Object);

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        var exception = Assert.Throws<InvalidOperationException>(() => bus.Publish(expected.Object));
        Assert.Contains("definition", exception.Message);
    }

    [Fact]
    public void Test_Exception_PublishProviderNotFound_Indirect()
    {
        var expected = new Mock<IFooInheritor>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = true,
            ReceiveInheritorEvents = true
        };

        var provider = new Mock<IServiceProvider>(MockBehavior.Strict);
        provider.Setup(s => s.GetService(typeof(IEventHandler<IFoo>)))
            .Returns(null);

        var bus = new InlineFlexibleEventBus<IFoo>(provider.Object);

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        var exception = Assert.Throws<InvalidOperationException>(() => bus.Publish(expected.Object));
        Assert.Contains("definition", exception.Message);
    }

    [Fact]
    public void Test_Exception_Subscribe_CallbackHandler()
    {
        byte callbackExecutions = 0;
        var callback = new Action<IFoo>(_ => { callbackExecutions++; });

        var handler = new FooHandler();

        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new FlexibleSubscriptionRequest<IFoo>
        {
            Callback = callback,
            Handler = handler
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

        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new FlexibleSubscriptionRequest<IFoo>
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
        var handler = new FooHandler();

        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new FlexibleSubscriptionRequest<IFoo>
        {
            Handler = handler,
            DrawHandlerFromServiceProvider = true
        }));
    }

    [Fact]
    public void Test_Exception_Subscribe_None()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new FlexibleSubscriptionRequest<IFoo>
        {
            DrawHandlerFromServiceProvider = false
        }));
    }

    [Fact]
    public void Test_Exception_Subscribe_Triple()
    {
        byte callbackExecutions = 0;
        var callback = new Action<IFoo>(_ => { callbackExecutions++; });

        var handler = new FooHandler();

        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        Assert.Throws<ArgumentException>(() => bus.SubmitSubscriptionRequest(new FlexibleSubscriptionRequest<IFoo>
        {
            Callback = callback,
            Handler = handler,
            DrawHandlerFromServiceProvider = true
        }));

        Assert.Equal(0, callbackExecutions);
        callback(null!);
        Assert.Equal(1, callbackExecutions);
    }

    [Fact]
    public void Test_SubscribeCallbackAndPublish_Direct()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var obj = new Mock<IFoo>();

        var isExecuted = false;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var action = new Action<IFoo>(a =>
        {
            Assert.Same(obj.Object, a);
            isExecuted = true;
        });
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Callback = action
        };

        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        var subscriptionCast = subscription as EventSubscription<IFoo>;
        Assert.NotNull(subscriptionCast);
        Assert.True(ReferenceEquals(bus, subscriptionCast.BusObjectReference));
        Assert.False(isExecuted);

        bus.Publish(obj.Object);
        Assert.True(isExecuted);
    }

    [Fact]
    public void Test_SubscribeCallbackAndPublish_Dual()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var obj = new Mock<IFooInheritor>();

        var executionCount1 = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var action1 = new Action<IFoo>(a =>
        {
            Assert.Same(obj.Object, a);
            executionCount1++;
        });

        var executionCount2 = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var action2 = new Action<IFoo>(a =>
        {
            Assert.Same(obj.Object, a);
            executionCount2++;
        });

        var subscription1 = bus.SubmitSubscriptionRequest(new FlexibleSubscriptionRequest<IFoo>
        {
            Callback = action1,
            ReceiveInheritorEvents = true
        });
        Assert.NotNull(subscription1);

        var subscription2 = bus.SubmitSubscriptionRequest(new FlexibleSubscriptionRequest<IFooInheritor>
        {
            Callback = action2,
            ReceiveInheritorEvents = true
        });
        Assert.NotNull(subscription2);
        Assert.NotSame(subscription1, subscription2);

        for (var i = 0; i < 25; i++)
        {
            if (i > 0)
            {
                bus.Publish(obj.Object);
            }

            Assert.Equal(i, executionCount1);
            Assert.Equal(i, executionCount2);
        }
    }

    [Fact]
    public void Test_SubscribeCallbackAndPublish_Indirect()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var obj = new Mock<IFooInheritor>();

        var executionCount = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var action = new Action<IFoo>(a =>
        {
            Assert.Same(obj.Object, a);
            executionCount++;
        });
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Callback = action,
            ReceiveInheritorEvents = true
        };

        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        Assert.Equal(0, executionCount);

        bus.Publish(obj.Object);
        Assert.Equal(1, executionCount);
    }

    [Fact]
    public void Test_SubscribeCallbackAndPublish_Indirect_NoExecution()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var obj = new Mock<IFooInheritor>();

        var executionCount = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var action = new Action<IFoo>(a =>
        {
            Assert.Same(obj.Object, a);
            executionCount++;
        });
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Callback = action
        };

        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        Assert.Equal(0, executionCount);

        bus.Publish(obj.Object);
        Assert.Equal(0, executionCount);

        action(obj.Object); // goofy coverage
        Assert.Equal(1, executionCount);
    }

    /// <summary>
    ///     Theory spin to confirm within the same test
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Test_SubscribeCallbackAndPublish_Indirect_Theory(bool allowInherited)
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var obj = new Mock<IFooInheritor>();

        var executionCount = 0;
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        var action = new Action<IFoo>(a =>
        {
            Assert.Same(obj.Object, a);
            executionCount++;
        });
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Callback = action,
            ReceiveInheritorEvents = allowInherited
        };

        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        Assert.Equal(0, executionCount);

        bus.Publish(obj.Object);
        Assert.Equal(allowInherited ? 1 : 0, executionCount);
    }

    [Fact]
    public void Test_SubscribeHandlerAndPublish_Direct()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var expected = new Mock<IFoo>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Handler = fooHandler
        };

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        for (var i = 1; i <= 5; i++)
        {
            bus.Publish(expected.Object);
            Assert.Equal(i, fooHandler.ExecutionCount);
        }
    }

    [Fact]
    public void Test_SubscribeHandlerAndPublish_Direct_ThenUnSubscribe()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var expected = new Mock<IFoo>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Handler = fooHandler
        };

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        const int loopNumber = 5;
        for (var i = 1; i <= loopNumber; i++)
        {
            bus.Publish(expected.Object);
            Assert.Equal(i, fooHandler.ExecutionCount);
        }

        Assert.True(subscription.Unsubscribe());
        for (var i = 1; i <= loopNumber; i++)
        {
            bus.Publish(expected.Object);
            Assert.Equal(loopNumber, fooHandler.ExecutionCount);
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Fact]
    public void Test_SubscribeHandlerAndPublish_Direct_ThenUnSubscribe_PlusFakeBus()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var expected = new Mock<IFoo>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Handler = fooHandler
        };

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        var bus2 = new InlineFlexibleEventBus<IFoo>(null!);
        var bus2Subscription = bus2.SubmitSubscriptionRequest(request);
        Assert.False(bus.Unsubscribe(bus2Subscription));
        Assert.False(bus2.Unsubscribe(subscription));
        Assert.True(bus2.Unsubscribe(bus2Subscription));

        const int loopNumber = 5;
        for (var i = 1; i <= loopNumber; i++)
        {
            bus.Publish(expected.Object);
            Assert.Equal(i, fooHandler.ExecutionCount);
        }

        Assert.True(subscription.Unsubscribe());
        for (var i = 1; i <= loopNumber; i++)
        {
            bus.Publish(expected.Object);
            Assert.Equal(loopNumber, fooHandler.ExecutionCount);
        }

        Assert.False(subscription.Unsubscribe());
    }

    [Fact]
    public void Test_SubscribeHandlerAndPublish_Indirect()
    {
        var bus = new InlineFlexibleEventBus<IFoo>(null!);

        var expected = new Mock<IFooInheritor>();

        var fooHandler = new FooHandler
        {
            ExpectedEvent = expected.Object
        };
        var request = new FlexibleSubscriptionRequest<IFoo>
        {
            Handler = fooHandler,
            ReceiveInheritorEvents = true
        };

        Assert.Empty(bus.TypeStates);
        Assert.Empty(bus.SubscriptionDictionaries);
        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.NotNull(subscription);
        // Don't test much deeper than "there is a thing here now"
        Assert.Single(bus.TypeStates);
        Assert.Single(bus.SubscriptionDictionaries);
        Assert.Equal(0, fooHandler.ExecutionCount);

        for (var i = 1; i <= 5; i++)
        {
            bus.Publish(expected.Object);
            Assert.Equal(i, fooHandler.ExecutionCount);
        }
    }

    private class FooHandler : IEventHandler<IFoo>
    {
        public IFoo ExpectedEvent { get; init; }
        public byte ExecutionCount { get; private set; }

        public void OnEvent(IFoo @event)
        {
            Assert.Same(ExpectedEvent, @event);
            ExecutionCount++;
        }
    }

    // ReSharper disable once MemberCanBePrivate.Global
    internal interface IFooInheritor : IFoo
    {
    }

    internal interface IFoo
    {
    }
}