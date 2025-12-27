// See https://aka.ms/new-console-template for more information

using Adventure.Staging.DependencyInjection;
using Adventure.Staging.Extensions;
using Microsoft.Extensions.DependencyInjection;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Busses.Central;
using RedShirt.Adventure.Utility.Events.General;
using RedShirt.Example.EventsUser.Events;
using RedShirt.Example.EventsUser.Events.Root;
using RedShirt.Example.EventsUser.Services;
using System.Reflection;

/*
 * A ServiceEnvelope contains a ServiceCollection
 *
 * The main benefit of making a ServiceEnvelope is to be able to
 * add callbacks that are run when the IServiceProvider is built. 
 */
var serviceProvider = new ServiceEnvelope()
    // Add the main event bus to handle events that derive from IDemoEvent
    .ConfigureCentralStructEventBus<IDemoEvent>()
    // Detect all handlers, add them to dependency injection, and set a callback in the envelope to register
    // them in the event bus when the service provider is built.
    // See Extensions/ServiceEnvelopeExtensions for more information.
    .PrepEvents<IDemoEvent>(Assembly.GetExecutingAssembly(), [], [])
    .AddSingleton<IEventBusErrorHandler, ErrorHandler>()
    // Services used by handlers still need to be added to dependency injection
    .AddSingleton<IExampleService, ExampleService>()
    // Build service provider
    .BuildServiceProvider();

var publishBus =  serviceProvider.GetRequiredService<ICentralStructEventBus<IDemoEvent>>();
/* Publish our events */
publishBus.Publish(new AsyncEvent());
publishBus.Publish(new SyncEvent());
publishBus.Publish(new ChainEvent
{
    Value = 5
});
publishBus.Publish(new ServiceEvent());
// The below events are handled by the same handler by virtue of inheriting from an intermediate interface
publishBus.Publish(new InheritedEventA());
publishBus.Publish(new InheritedEventB());

// Start the thread that shall handle async events
Task.Run(async () =>
{
    var bus = serviceProvider.GetRequiredService<IAsyncDeferredBranchEventRepository<IDemoEvent>>();
    while (true)
    {
        await bus.WaitForEventAsync();
        await bus.RunUntilEmptyAsync();
    }
});

var syncBus = serviceProvider.GetRequiredService<IDeferredBranchEventRepository<IDemoEvent>>();
// Run for 5s
for (var i = 0; i < 10; i++)
{
    // Run for up to 2ms per iteration
    syncBus.RunBatch(2);
    await Task.Delay(TimeSpan.FromMilliseconds(500));
}