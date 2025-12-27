using RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Busses.NonAsync.Struct;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.UnitTests.Tests.Busses.NonAsync;

public class DeferredStructInlineEventBusTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Test_Publish(int value)
    {
        var backEnd = new Mock<IDeferredEventRepository<IFoo>>();

        var bus = new DeferredInlineStructEventBus<IFoo>(backEnd.Object);
        bus.Publish(new FooInheritor {A = value});

        backEnd.Verify(b => b.Enqueue(It.IsAny<IFoo>()), Times.Once);
        backEnd.Verify(b => b.Enqueue(It.Is<IFoo>(f => f.A == value)), Times.Once);
        backEnd.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public async Task Test_Subscribe(bool provider, bool asyncProvider)
    {
        var handler = new Mock<IBusEventHandler<IFoo>>();
        var asyncHandler = new Mock<IAsyncBusEventHandler<IFoo>>();

        var invocations = 0;
        var asyncInvocations = 0;

        var request = new EventBusSubscriptionRequest<IFoo>
        {
            AsyncCallback = (_, _) =>
            {
                asyncInvocations++;
                return Task.CompletedTask;
            },
            AsyncHandler = asyncHandler.Object,
            Callback = _ => { invocations++; },
            Handler = handler.Object,
            DrawAsyncHandlerFromServiceProvider = asyncProvider,
            DrawHandlerFromServiceProvider = provider
        };
        var response = new Mock<IEventSubscription<IFoo>>(MockBehavior.Strict);

        var backEnd = new Mock<IDeferredEventRepository<IFoo>>(MockBehavior.Strict);
        EventBusSubscriptionRequest<IFoo> storedRequest = null;
        backEnd.Setup(b => b.SubmitSubscriptionRequest(request))
            .Callback((EventBusSubscriptionRequest<IFoo> r) => { storedRequest = r; })
            .Returns(response.Object);

        var bus = new DeferredInlineStructEventBus<IFoo>(backEnd.Object);

        var subscription = bus.SubmitSubscriptionRequest(request);
        Assert.Same(response.Object, subscription);

        Assert.NotNull(storedRequest);
        Assert.Same(request.Callback, storedRequest.Callback);
        Assert.Same(request.AsyncCallback, storedRequest.AsyncCallback);
        Assert.Same(request.Handler, storedRequest.Handler);
        Assert.Same(request.AsyncHandler, storedRequest.AsyncHandler);
        Assert.Equal(provider, storedRequest.DrawHandlerFromServiceProvider);
        Assert.Equal(asyncProvider, storedRequest.DrawAsyncHandlerFromServiceProvider);
        Assert.Equal(0, invocations);
        Assert.Equal(0, asyncInvocations);

        // Coverage afterthought
        request.Callback(null!);
        await request.AsyncCallback(null!, TestContext.Current.CancellationToken);

        Assert.Equal(1, invocations);
        Assert.Equal(1, asyncInvocations);

        backEnd.Verify(b => b.SubmitSubscriptionRequest(It.IsAny<EventBusSubscriptionRequest<IFoo>>()), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Test_Unsubscribe(bool response)
    {
        var subscription = new Mock<IEventSubscription<IFoo>>(MockBehavior.Strict);

        var backEnd = new Mock<IDeferredEventRepository<IFoo>>(MockBehavior.Strict);
        backEnd.Setup(b => b.Unsubscribe(subscription.Object))
            .Returns(response);

        var bus = new DeferredInlineStructEventBus<IFoo>(backEnd.Object);
        var returned = bus.Unsubscribe(subscription.Object);
        Assert.Equal(response, returned);

        backEnd.Verify(b => b.Unsubscribe(It.IsAny<IEventSubscription<IFoo>>()), Times.Once);
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public struct FooInheritor : IFoo
    {
        public int A { get; init; }
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public interface IFoo
    {
        int A { get; }
    }
}