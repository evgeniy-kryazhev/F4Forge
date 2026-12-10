using System.Runtime.CompilerServices;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed class PluginLifetimeTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task TemporaryRegistrationsAndResourcesAreCollectibleBeforeShutdown()
    {
        var lifetime = new PluginLifetime();
        var temporary = CreateTemporaryRegistrations(lifetime);
        var (retainedHandle, resource) = DisposeAndKeepHandle(lifetime);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.All(temporary, reference => Assert.False(reference.IsAlive));
        Assert.False(resource.IsAlive);
        GC.KeepAlive(retainedHandle);
        GC.KeepAlive(lifetime);

        lifetime.Close();
        await lifetime.Completion.WaitAsync(Timeout);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference[] CreateTemporaryRegistrations(PluginLifetime lifetime)
    {
        var registrations = new WeakReference[100_000];
        for (var index = 0; index < registrations.Length; index++)
        {
            var resource = new Resource();
            var registration = lifetime.Own(resource);
            registration.Dispose();
            registration.Dispose();
            Assert.Equal(1, resource.Disposals);
            registrations[index] = new WeakReference(registration);
        }
        return registrations;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (IDisposable, WeakReference) DisposeAndKeepHandle(PluginLifetime lifetime)
    {
        var resource = new Resource();
        var registration = lifetime.Own(resource);
        registration.Dispose();
        return (registration, new WeakReference(resource));
    }

    [Fact]
    public async Task RegistrationRacingShutdownIsDisposedExactlyOnce()
    {
        var lifetime = new PluginLifetime();
        var begin = Signal();
        var resources = Enumerable.Range(0, 256).Select(_ => new Resource()).ToArray();
        var register = Task.Run(async () =>
        {
            await begin.Task;
            foreach (var resource in resources)
            {
                try
                {
                    lifetime.Own(resource);
                }
                catch (ObjectDisposedException)
                {
                    // The lifetime also cleans up registrations it rejects.
                }
            }
        });
        var close = Task.Run(async () =>
        {
            await begin.Task;
            lifetime.Close();
        });
        begin.SetResult();
        await Task.WhenAll(register, close, lifetime.Completion).WaitAsync(Timeout);
        Assert.All(resources, resource => Assert.Equal(1, resource.Disposals));
    }

    [Fact]
    public async Task ShutdownDrainsIndividualDisposalWithoutHoldingTheRegistryLock()
    {
        var lifetime = new PluginLifetime();
        var entered = Signal();
        var release = Signal();
        var order = new List<int>();
        lifetime.Own(new Resource(() => order.Add(1)));
        var inFlight = new Resource(() =>
        {
            entered.SetResult();
            release.Task.GetAwaiter().GetResult();
        });
        var registration = lifetime.Own(inFlight);
        lifetime.Own(new Resource(() => order.Add(2)));
        var dispose = Task.Run(registration.Dispose);
        try
        {
            await entered.Task.WaitAsync(Timeout);
            await Task.Run(lifetime.Close).WaitAsync(Timeout);
            Assert.False(lifetime.Completion.IsCompleted);
            Assert.Equal([2, 1], order);
        }
        finally
        {
            release.TrySetResult();
            await Task.WhenAll(dispose, lifetime.Completion).WaitAsync(Timeout);
        }
        Assert.Equal(1, inFlight.Disposals);
    }

    [Fact]
    public async Task CleanupCanReenterItsRegistrationAndCloseTheOwner()
    {
        var lifetime = new PluginLifetime();
        IDisposable? own = null;
        var nested = new Resource();
        var resource = new Resource(() =>
        {
            own!.Dispose();
            lifetime.Close();
            Assert.False(lifetime.Completion.IsCompleted);
        });
        own = lifetime.Own(resource);
        lifetime.Own(nested);

        await Task.Run(own.Dispose).WaitAsync(Timeout);
        await lifetime.Completion.WaitAsync(Timeout);
        Assert.Equal(1, resource.Disposals);
        Assert.Equal(1, nested.Disposals);
    }

    [Fact]
    public async Task FailedIndividualCleanupIsNotRetriedAndShutdownReportsOtherFailures()
    {
        var lifetime = new PluginLifetime();
        var first = new Resource(() => throw new InvalidOperationException("individual"));
        var registration = lifetime.Own(first);
        Assert.Equal("individual", Assert.Throws<InvalidOperationException>(registration.Dispose).Message);
        registration.Dispose();

        var healthy = new Resource();
        lifetime.Own(healthy);
        lifetime.Own(new Resource(() => throw new InvalidOperationException("shutdown")));
        var failure = Assert.Single(Assert.Throws<AggregateException>(lifetime.Close).InnerExceptions);
        Assert.Equal("shutdown", failure.Message);
        await lifetime.Completion.WaitAsync(Timeout);
        Assert.Equal(1, first.Disposals);
        Assert.Equal(1, healthy.Disposals);
    }

    private static TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    private sealed class Resource(Action? cleanup = null) : IDisposable
    {
        private int _disposals;

        internal int Disposals => Volatile.Read(ref _disposals);

        public void Dispose()
        {
            Interlocked.Increment(ref _disposals);
            cleanup?.Invoke();
        }
    }
}
