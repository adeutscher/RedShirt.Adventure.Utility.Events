using RedShirt.Adventure.Utility.DependencyInjection.Abstractions;
using RedShirt.Adventure.Utility.Events.Abstractions.Busses.Async;
using RedShirt.Adventure.Utility.Events.Abstractions.Busses.NonAsync;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Busses.Async;
using RedShirt.Adventure.Utility.Events.Busses.Central;
using RedShirt.Adventure.Utility.Events.Busses.NonAsync;
using RedShirt.Adventure.Utility.Events.General;

namespace RedShirt.Adventure.Utility.Events.Extensions;

public static class ServiceClusterExtensions
{
    public static IServiceCluster ConfigureCentralClassEventBus<TBase>(this IServiceCluster serviceCluster)
    {
        return serviceCluster
            .AddSingleton<ICentralClassEventBus<TBase>, CentralClassEventBus<TBase>>()
            .AddSingleton<IAsyncDeferredEventRepository<TBase>, AsyncDeferredEventRepository<TBase>>()
            .AddSingleton<IDeferredEventRepository<TBase>, DeferredEventRepository<TBase>>();
    }

    public static IServiceCluster ConfigureCentralClassEventBus<TBase, TErrorHandler>(
        this IServiceCluster serviceCluster)
        where TErrorHandler : class, IEventBusErrorHandler
    {
        return serviceCluster
            .ConfigureCentralClassEventBus<TBase>()
            .AddSingleton<IEventBusErrorHandler, TErrorHandler>();
    }

    public static IServiceCluster ConfigureCentralStructEventBus<TBase>(this IServiceCluster serviceCluster)
    {
        return serviceCluster
            .AddSingleton<ICentralStructEventBus<TBase>, CentralStructEventBus<TBase>>()
            .AddSingleton<IAsyncDeferredEventRepository<TBase>, AsyncDeferredEventRepository<TBase>>()
            .AddSingleton<IDeferredEventRepository<TBase>, DeferredEventRepository<TBase>>();
    }

    public static IServiceCluster ConfigureCentralStructEventBus<TBase, TErrorHandler>(
        this IServiceCluster serviceCluster)
        where TErrorHandler : class, IEventBusErrorHandler
    {
        return serviceCluster
            .ConfigureCentralStructEventBus<TBase>()
            .AddSingleton<IEventBusErrorHandler, TErrorHandler>();
    }
}