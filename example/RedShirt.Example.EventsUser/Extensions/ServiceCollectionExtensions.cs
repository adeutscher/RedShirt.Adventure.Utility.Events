using Microsoft.Extensions.DependencyInjection;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Busses.Async;
using RedShirt.Adventure.Utility.Events.Busses.Central;
using RedShirt.Adventure.Utility.Events.Busses.NonAsync;
using RedShirt.Adventure.Utility.Events.Busses.NonAsync.Struct;

namespace Adventure.Staging.Extensions;

public static class ServiceClusterExtensions
{
    public static IServiceCollection AddStaging(this IServiceCollection cluster)
    {
        return cluster;
    }

    public static IServiceCollection ConfigureCentralStructEventBus<TBase>(this IServiceCollection serviceCollection)
    {
        return serviceCollection
            .AddSingleton<ICentralStructEventBus<TBase>, CentralStructEventBus<TBase>>()
            .AddSingleton<IInlineBranchStructEventBus<TBase>, InlineStructEventBus<TBase>>()
            .AddSingleton<IAsyncDeferredBranchEventRepository<TBase>, AsyncDeferredEventRepository<TBase>>()
            .AddSingleton<IDeferredBranchEventRepository<TBase>, DeferredEventRepository<TBase>>();
    }
}