using RedShirt.Adventure.Utility.DependencyInjection;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Extensions;
using RedShirt.Adventure.Utility.Events.General;

namespace RedShirt.Adventure.Utility.Events.IntegrationTests.Tests.Extensions;

public class ServiceClusterExtensionTests
{
    [Fact]
    public void Test_CentralClassEventBus_DependencyInjection()
    {
        var provider = new ServiceCluster()
            .ConfigureCentralClassEventBus<IFoo, MockHandler>()
            .BuildServiceProvider();

        var bus = provider.GetRequiredService<ICentralClassEventBus<IFoo>>();
        Assert.NotNull(bus);
    }

    [Fact]
    public void Test_CentralClassEventBus_DependencyInjection_2()
    {
        var provider = new ServiceCluster()
            .ConfigureCentralClassEventBus<IFoo>()
            .AddSingleton<IEventBusErrorHandler, MockHandler>()
            .BuildServiceProvider();

        var bus = provider.GetRequiredService<ICentralClassEventBus<IFoo>>();
        Assert.NotNull(bus);
    }

    [Fact]
    public void Test_CentralStructEventBus_DependencyInjection()
    {
        var provider = new ServiceCluster()
            .ConfigureCentralStructEventBus<IFoo, MockHandler>()
            .BuildServiceProvider();

        var bus = provider.GetRequiredService<ICentralStructEventBus<IFoo>>();
        Assert.NotNull(bus);
    }

    [Fact]
    public void Test_CentralStructEventBus_DependencyInjection_2()
    {
        var provider = new ServiceCluster()
            .ConfigureCentralStructEventBus<IFoo>()
            .AddSingleton<IEventBusErrorHandler, MockHandler>()
            .BuildServiceProvider();

        var bus = provider.GetRequiredService<ICentralStructEventBus<IFoo>>();
        Assert.NotNull(bus);
    }

    [Fact]
    public void Test_Coverage()
    {
        var handler = new MockHandler();
        Assert.Throws<NotImplementedException>(() => handler.Handle(GetType(), new Exception()));
    }

    private interface IFoo;

    // ReSharper disable once ClassNeverInstantiated.Local
    private class MockHandler : IEventBusErrorHandler
    {
        public void Handle(Type eventType, Exception exception)
        {
            throw new NotImplementedException();
        }
    }
}