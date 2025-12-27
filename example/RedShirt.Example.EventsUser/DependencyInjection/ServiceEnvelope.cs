using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Adventure.Staging.DependencyInjection;

public interface IServiceEnvelope
{
    IServiceCollection Services { get; }
    IServiceEnvelope AddOnBuildCallback(Action<IServiceProvider> callback);

    IServiceEnvelope AddSingleton<TService, TImplementation>()
        where TService : class
        where TImplementation : class, TService;

    IServiceEnvelope AddSingletonWithImmediateInstantiation<TService, TImplementation>()
        where TService : class
        where TImplementation : class, TService;

    IServiceEnvelope AddSingletonWithImmediateInstantiation<TService>()
        where TService : class;

    IServiceProvider BuildServiceProvider();
    IServiceEnvelope Configure<TOptions>(IConfiguration configuration) where TOptions : class;
}

public class ServiceEnvelope : IServiceEnvelope
{
    private readonly List<Action<IServiceProvider>> _callbacks = [];
    public IServiceCollection Services { get; } = new ServiceCollection();

    public IServiceProvider BuildServiceProvider()
    {
        var provider = Services.BuildServiceProvider();
        foreach (var callback in _callbacks)
        {
            callback(provider);
        }

        return provider;
    }

    public IServiceEnvelope AddSingleton<TService, TImplementation>()
        where TService : class
        where TImplementation : class, TService
    {
        Services.AddSingleton<TService, TImplementation>();
        return this;
    }

    public IServiceEnvelope AddSingletonWithImmediateInstantiation<TService, TImplementation>()
        where TService : class
        where TImplementation : class, TService
    {
        Services.AddSingleton<TService, TImplementation>();
        AddOnBuildCallback(provider => provider.GetService<TService>());
        return this;
    }

    public IServiceEnvelope AddSingletonWithImmediateInstantiation<TService>() where TService : class
    {
        Services.AddSingleton<TService>();
        return this;
    }

    public IServiceEnvelope Configure<TOptions>(IConfiguration configuration) where TOptions : class
    {
        Services.Configure<TOptions>(configuration);
        return this;
    }

    public IServiceEnvelope AddOnBuildCallback(Action<IServiceProvider> callback)
    {
        _callbacks.Add(callback);
        return this;
    }
}