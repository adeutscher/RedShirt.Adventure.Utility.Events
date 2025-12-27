using Adventure.Staging.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using RedShirt.Adventure.Utility.Events.Abstractions.General;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Extensions;
using RedShirt.Adventure.Utility.Events.Abstractions.General.Models;
using System.Reflection;

namespace Adventure.Staging.Extensions;

public static class ServiceEnvelopeExtensions
{
    // ReSharper disable once ConvertToExtensionBlock
    private static IServiceEnvelope PrepAsyncEvents<T>(this IServiceEnvelope serviceEnvelope, Assembly assembly,
        Type[] excludeFromDiTypes, Type[] excludeFromEventBusTypes)
    {
        serviceEnvelope
            .Services
            .ConfigureCentralStructEventBus<T>();

        foreach (var potentialHandlerType in assembly.GetTypes())
        {
            if (!potentialHandlerType.IsClass)
            {
                continue;
            }

            if (excludeFromEventBusTypes.Any(excludeType => excludeType.IsAssignableFrom(potentialHandlerType)))
            {
                continue;
            }

            foreach (var @interface in potentialHandlerType.GetInterfaces())
            {
                if (!@interface.IsGenericType)
                {
                    // Does not have generic arguments, invalid
                    continue;
                }

                if (typeof(IAsyncBusEventHandler<T>).Name != @interface.Name)
                {
                    continue;
                }

                var genericType = @interface
                    .GetGenericArguments()
                    .FirstOrDefault();

                if (!typeof(T).IsAssignableFrom(genericType))
                {
                    continue;
                }

                if (!excludeFromDiTypes.Any(excludeType => excludeType.IsAssignableFrom(potentialHandlerType)))
                {
                    serviceEnvelope.Services.AddSingleton(potentialHandlerType);
                }

                serviceEnvelope.AddOnBuildCallback(serviceProvider =>
                {
                    var handlerInstance = serviceProvider.GetRequiredService(potentialHandlerType);

                    var eventBus = serviceProvider.GetRequiredService<ICentralStructEventBus<T>>();
                    var method = typeof(CentralBusExtensions)
                        .GetMethods()
                        .FirstOrDefault(m =>
                            m is
                            {
                                Name: nameof(CentralBusExtensions.SubscribeBackground), IsGenericMethod: true,
                                IsStatic: true
                            }
                            && m.GetParameters().Length == 2
                            && m.GetParameters()[1].ParameterType.Name == typeof(IAsyncBusEventHandler<T>).Name)!
                        .MakeGenericMethod(genericType, typeof(T));
                    method.Invoke(null, [eventBus, handlerInstance]);
                });
            }
        }

        return serviceEnvelope;
    }

    // ReSharper disable once ConvertToExtensionBlock
    private static IServiceEnvelope PrepSyncEvents<T>(this IServiceEnvelope serviceEnvelope, Assembly assembly,
        Type[] excludeFromDiTypes, Type[] excludeFromEventBusTypes)
    {
        serviceEnvelope
            .Services
            .ConfigureCentralStructEventBus<T>();

        foreach (var potentialHandlerType in assembly.GetTypes())
        {
            if (!potentialHandlerType.IsClass)
            {
                continue;
            }

            if (excludeFromEventBusTypes.Any(excludeType => excludeType.IsAssignableFrom(potentialHandlerType)))
            {
                continue;
            }

            foreach (var @interface in potentialHandlerType.GetInterfaces())
            {
                if (!@interface.IsGenericType)
                {
                    // Does not have generic arguments, invalid
                    continue;
                }

                if (typeof(IBusEventHandler<T>).Name != @interface.Name)
                {
                    continue;
                }

                var genericType = @interface
                    .GetGenericArguments()
                    .FirstOrDefault();

                if (!typeof(T).IsAssignableFrom(genericType))
                {
                    continue;
                }

                if (!excludeFromDiTypes.Any(excludeType => excludeType.IsAssignableFrom(potentialHandlerType)))
                {
                    serviceEnvelope.Services.AddSingleton(potentialHandlerType);
                }

                serviceEnvelope.AddOnBuildCallback(serviceProvider =>
                {
                    var handlerInstance = serviceProvider.GetRequiredService(potentialHandlerType);

                    var eventBus = serviceProvider.GetRequiredService<ICentralStructEventBus<T>>();
                    var method = typeof(CentralBusExtensions)
                        .GetMethods()
                        .FirstOrDefault(m =>
                            m is
                            {
                                Name: nameof(CentralBusExtensions.SubscribeForeground), IsGenericMethod: true,
                                IsStatic: true
                            }
                            && m.GetParameters().Length == 2
                            && m.GetParameters()[1].ParameterType.Name == typeof(IBusEventHandler<T>).Name)!
                        .MakeGenericMethod(genericType, typeof(T));
                    method.Invoke(null, [eventBus, handlerInstance]);
                });
            }
        }

        return serviceEnvelope;
    }

    public static IServiceEnvelope ConfigureCentralStructEventBus<TBase>(this IServiceEnvelope serviceEnvelope)
    {
        serviceEnvelope
            .Services
            .ConfigureCentralStructEventBus<TBase>();
        return serviceEnvelope;
    }

    /// <summary>
    /// </summary>
    /// <param name="serviceEnvelope"></param>
    /// <param name="assembly">Assembly to peruse for handlers</param>
    /// <param name="excludeFromDependencyInjectionTypes">
    ///     Classes derived from classes in this array will not be added to
    ///     dependency injection. For example, in a Unity project one would want to add objects derived from the Component
    ///     class to dependency injection.
    /// </param>
    /// <param name="excludeFromEventBusTypes"></param>
    /// <typeparam name="T">
    ///     Classes derived from classes in this array will not be added to the bus, on the assumption that
    ///     they're manually handled later on. This could be useful for items added to dependency injection under the label of
    ///     an interface.
    /// </typeparam>
    /// <returns></returns>
    public static IServiceEnvelope PrepEvents<T>(this IServiceEnvelope serviceEnvelope, Assembly assembly,
        Type[] excludeFromDependencyInjectionTypes, Type[] excludeFromEventBusTypes)
    {
        return serviceEnvelope
            .PrepAsyncEvents<T>(assembly, excludeFromDependencyInjectionTypes, excludeFromEventBusTypes)
            .PrepSyncEvents<T>(assembly, excludeFromDependencyInjectionTypes, excludeFromEventBusTypes);
    }
}