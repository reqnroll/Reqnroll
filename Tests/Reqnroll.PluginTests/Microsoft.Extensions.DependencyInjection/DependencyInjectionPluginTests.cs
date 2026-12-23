using System;
using System.Reflection;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Reqnroll.BoDi;
using Reqnroll.Microsoft.Extensions.DependencyInjection;
using Reqnroll.Plugins;
using Xunit;

namespace Reqnroll.PluginTests.Microsoft.Extensions.DependencyInjection;

public class DependencyInjectionPluginTests
{
    [Fact]
    public void DisposingGlobalContainer_DisposesSingletonServices()
    {
        var container = CreateGlobalContainer(typeof(DisposableDependencies));
        var service = ResolveRootServiceProvider(container).GetRequiredService<DisposableService>();

        container.Dispose();

        service.IsDisposed.Should().BeTrue();
    }

    [Fact]
    public void DisposingGlobalContainer_DisposesAsyncOnlySingletonServices()
    {
        var container = CreateGlobalContainer(typeof(AsyncDisposableDependencies));
        var service = ResolveRootServiceProvider(container).GetRequiredService<AsyncDisposableService>();

        container.Dispose();

        service.IsDisposed.Should().BeTrue();
    }

    // Scenario containers only ever see scopes, so the global container's IServiceProvider is never resolved in a test run.
    // Resolving the root provider the way the scope factories do keeps the test from disposing it through that registration.
    private static IServiceProvider ResolveRootServiceProvider(ObjectContainer container)
    {
        var holderType = typeof(DependencyInjectionPlugin).GetNestedType("RootServiceProviderContainer", BindingFlags.NonPublic)!;
        var holder = container.Resolve(holderType);
        return (IServiceProvider)holderType.GetProperty("ServiceProvider")!.GetValue(holder);
    }

    private static ObjectContainer CreateGlobalContainer(Type dependenciesType)
    {
        var assemblyMock = new Mock<Assembly>();
        assemblyMock.Setup(m => m.GetTypes()).Returns([dependenciesType]);
        var testRunnerManagerMock = new Mock<ITestRunnerManager>();
        testRunnerManagerMock.Setup(m => m.BindingAssemblies).Returns([assemblyMock.Object]);

        var container = new ObjectContainer();
        container.RegisterInstanceAs(testRunnerManagerMock.Object);

        var runtimePluginEvents = new RuntimePluginEvents();
        new DependencyInjectionPlugin().Initialize(runtimePluginEvents, null, null);
        runtimePluginEvents.RaiseCustomizeGlobalDependencies(container, null);

        return container;
    }

    private class DisposableDependencies
    {
        [ScenarioDependencies]
        public static IServiceCollection GetServices() => new ServiceCollection().AddSingleton<DisposableService>();
    }

    private class AsyncDisposableDependencies
    {
        [ScenarioDependencies]
        public static IServiceCollection GetServices() => new ServiceCollection().AddSingleton<AsyncDisposableService>();
    }

    private class DisposableService : IDisposable
    {
        public bool IsDisposed { get; private set; }

        public void Dispose() => IsDisposed = true;
    }

    private class AsyncDisposableService : IAsyncDisposable
    {
        public bool IsDisposed { get; private set; }

        public async ValueTask DisposeAsync()
        {
            await Task.Yield();
            IsDisposed = true;
        }
    }
}
