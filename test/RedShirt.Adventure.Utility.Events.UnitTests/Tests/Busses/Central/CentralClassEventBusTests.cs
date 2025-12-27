using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using RedShirt.Adventure.Utility.Events.Busses.Central;
using System;
using System.Threading.Tasks;

namespace RedShirt.Adventure.Utility.Events.UnitTests.Tests.Busses.Central;

public class CentralClassEventBusTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Test_Publish(int value)
    {
        var background = new Mock<IAsyncDeferredBranchEventRepository<IFoo>>();
        var foreground = new Mock<IDeferredBranchEventRepository<IFoo>>();
        var immediate = new Mock<IInlineBranchClassEventBus<IFoo>>();

        background
            .Setup(b => b.HasSubscriptions(It.IsAny<Type>()))
            .Returns(true);
        foreground
            .Setup(b => b.HasSubscriptions(It.IsAny<Type>()))
            .Returns(true);
        immediate
            .Setup(b => b.HasSubscriptions(It.IsAny<Type>()))
            .Returns(true);

        var bus = new CentralClassEventBus<IFoo>(background.Object, foreground.Object, immediate.Object);
        bus.Publish(new FooInheritor {A = value});

        background.Verify(b => b.HasSubscriptions(It.IsAny<Type>()), Times.Once);
        background.Verify(b => b.Enqueue(It.IsAny<IFoo>()), Times.Once);
        background.Verify(b => b.Enqueue(It.Is<IFoo>(f => f.A == value)), Times.Once);
        background.VerifyNoOtherCalls();

        foreground.Verify(f => f.HasSubscriptions(It.IsAny<Type>()), Times.Once);
        foreground.Verify(b => b.Enqueue(It.IsAny<IFoo>()), Times.Once);
        foreground.Verify(b => b.Enqueue(It.Is<IFoo>(f => f.A == value)), Times.Once);
        foreground.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public async Task Test_Subscribe_Background(bool provider, bool asyncProvider)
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

        var background = new Mock<IAsyncDeferredBranchEventRepository<IFoo>>();
        var foreground = new Mock<IDeferredBranchEventRepository<IFoo>>(MockBehavior.Strict);
        var immediate = new Mock<IInlineBranchClassEventBus<IFoo>>(MockBehavior.Strict);

        background
            .Setup(b => b.HasSubscriptions(It.IsAny<Type>()))
            .Returns(true);
        foreground
            .Setup(b => b.HasSubscriptions(It.IsAny<Type>()))
            .Returns(true);
        immediate
            .Setup(b => b.HasSubscriptions(It.IsAny<Type>()))
            .Returns(true);

        EventBusSubscriptionRequest<IFoo> storedRequest = null;
        background.Setup(b => b.SubmitSubscriptionRequest(request))
            .Callback((EventBusSubscriptionRequest<IFoo> r) => { storedRequest = r; })
            .Returns(response.Object);

        var bus = new CentralClassEventBus<IFoo>(background.Object, foreground.Object, immediate.Object);

        var subscription = bus.SubmitBackgroundSubscriptionRequest(request);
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

        background.Verify(b => b.SubmitSubscriptionRequest(It.IsAny<EventBusSubscriptionRequest<IFoo>>()), Times.Once);

        background.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public async Task Test_Subscribe_Foreground(bool provider, bool asyncProvider)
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

        var background = new Mock<IAsyncDeferredBranchEventRepository<IFoo>>(MockBehavior.Strict);
        var foreground = new Mock<IDeferredBranchEventRepository<IFoo>>();
        var immediate = new Mock<IInlineBranchClassEventBus<IFoo>>(MockBehavior.Strict);

        EventBusSubscriptionRequest<IFoo> storedRequest = null;
        foreground.Setup(b => b.SubmitSubscriptionRequest(request))
            .Callback((EventBusSubscriptionRequest<IFoo> r) => { storedRequest = r; })
            .Returns(response.Object);

        var bus = new CentralClassEventBus<IFoo>(background.Object, foreground.Object, immediate.Object);

        var subscription = bus.SubmitForegroundSubscriptionRequest(request);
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

        foreground.Verify(b => b.SubmitSubscriptionRequest(It.IsAny<EventBusSubscriptionRequest<IFoo>>()), Times.Once);

        foreground.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true, true, false, true)]
    [InlineData(true, false, false, true)]
    [InlineData(false, true, false, true)]
    [InlineData(false, false, true, true)]
    [InlineData(false, false, false, false)]
    public void Test_Unsubscribe(bool backgroundResponse, bool foregroundResponse, bool immediateResponse,
        bool expectedResponse)
    {
        var subscription = new Mock<IEventSubscription<IFoo>>(MockBehavior.Strict);

        var background = new Mock<IAsyncDeferredBranchEventRepository<IFoo>>(MockBehavior.Strict);
        background.Setup(b => b.Unsubscribe(subscription.Object))
            .Returns(backgroundResponse);
        var foreground = new Mock<IDeferredBranchEventRepository<IFoo>>(MockBehavior.Strict);
        foreground.Setup(b => b.Unsubscribe(subscription.Object))
            .Returns(foregroundResponse);
        var immediate = new Mock<IInlineBranchClassEventBus<IFoo>>(MockBehavior.Strict);
        immediate.Setup(b => b.Unsubscribe(subscription.Object))
            .Returns(immediateResponse);

        var bus = new CentralClassEventBus<IFoo>(background.Object, foreground.Object, immediate.Object);

        var returned = bus.Unsubscribe(subscription.Object);
        Assert.Equal(expectedResponse, returned);

        background.Verify(b => b.Unsubscribe(It.IsAny<IEventSubscription<IFoo>>()), Times.Once);
        foreground.Verify(b => b.Unsubscribe(It.IsAny<IEventSubscription<IFoo>>()), Times.Once);
        immediate.Verify(b => b.Unsubscribe(It.IsAny<IEventSubscription<IFoo>>()), Times.Once);
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public class FooInheritor : IFoo
    {
        public int A { get; init; }
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public interface IFoo
    {
        int A { get; }
    }
}