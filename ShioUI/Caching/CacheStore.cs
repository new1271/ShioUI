using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

using RiceTea.Core;
using RiceTea.Core.Buffers;
using RiceTea.Core.Helpers;

namespace ShioUI.Caching;

public static partial class CacheStore
{
    public static unsafe CacheStore<T> Create<T, TEnumerable>(TEnumerable enumerable) where T : class where TEnumerable : IEnumerable<T>
        => new CacheStore<T>(new EnumerableWrapperObject<T, TEnumerable>(enumerable),
            &EnumerableWrapperObject<T, TEnumerable>.CreateCacheBody,
            &EnumerableWrapperObject<T, TEnumerable>.DestroyCacheBody);

    public static unsafe CacheStore<T> Create<T, TEnumerable>(ArrayPool<T> pool, TEnumerable enumerable) where T : class where TEnumerable : IEnumerable<T>
        => new CacheStore<T>(new EnumerableWrapperObject<T, TEnumerable>(pool, enumerable),
            &EnumerableWrapperObject<T, TEnumerable>.CreateCacheBody,
            &EnumerableWrapperObject<T, TEnumerable>.DestroyCacheBody);
}

public sealed unsafe partial class CacheStore<T> : IDisposable
{
    private static readonly Pool<Node> _snapshotPool = new(initialLength: 32);

    private readonly Dictionary<ulong, Node> _snapshotDict = new();
    private readonly Lock _syncLock = new();
    private readonly object? _owner;
    private readonly delegate* managed<object?, Body> _createCacheBodyFunc;
    private readonly delegate* managed<object?, in Body, void> _destroyCacheBodyFunc;

    private Node? _lastSnapshot;
    private ulong _lastVersion;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CacheStore(object? owner,
        delegate* managed<object?, Body> createCacheBodyFunc,
        delegate* managed<object?, in Body, void> destroyCacheBodyFunc)
    {
        _owner = owner;
        _createCacheBodyFunc = createCacheBodyFunc;
        _destroyCacheBodyFunc = destroyCacheBodyFunc;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Update(ulong version)
    {
        lock (_syncLock)
        {
            if (Cells.Exchange(ref _lastVersion, version) == version)
                return;
            Node? lastSnapshot = Cells.Exchange(ref _lastSnapshot, null);
            if (lastSnapshot is not null)
                Dereference(lastSnapshot);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Scope EnterScope()
    {
        Node? snapshot = Atomics.Read(ref _lastSnapshot);
        if (snapshot is not null)
        {
            snapshot.EnterBarrier();
            try
            {
                if (!ReferenceEquals(this, snapshot.Owner))
                    goto Slow;
                snapshot.AddRef();
            }
            finally
            {
                snapshot.ExitBarrier();
            }
            return new Scope(snapshot);
        }

    Slow:
        return new Scope(GetSnapshotSlow());
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private Node GetSnapshotSlow()
    {
        lock (_syncLock)
        {
            Node snapshot = Core();
            snapshot.AddRef();
            _lastSnapshot = snapshot;
            return snapshot;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        Node Core()
        {
            Node? snapshot = _lastSnapshot;
            if (snapshot is not null)
            {
                snapshot.EnterBarrier();
                try
                {
                    if (!ReferenceEquals(this, snapshot.Owner))
                        goto Create;
                    snapshot.AddRef();
                }
                finally
                {
                    snapshot.ExitBarrier();
                }
                return snapshot;
            }

        Create:
            snapshot = _snapshotPool.Rent();

            ulong version = Atomics.Read(ref _lastVersion);
            snapshot.Body = _createCacheBodyFunc(_owner);

            snapshot.AddRef();
            snapshot.Version = version;
            snapshot.Owner = this;
            _snapshotDict[version] = snapshot;
            return snapshot;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Dereference(Node node)
    {
        node.EnterBarrier();
        try
        {
            if (!ReferenceEquals(this, node.Owner) || node.RemoveRef())
                return;
            lock (_syncLock)
            {
                DebugHelper.ThrowIf(ReferenceEquals(Atomics.Read(ref _lastSnapshot), node));
                ((ICollection<KeyValuePair<ulong, Node>>)_snapshotDict).Remove(KeyValuePair.Create(node.Version, node));
            }
            _destroyCacheBodyFunc(_owner, node.Body);
            node.CleanUp();
            _snapshotPool.Return(node);
        }
        finally
        {
            node.ExitBarrier();
        }
    }

    public void Dispose()
    {
        lock (_syncLock)
        {
            Node? lastSnapshot = Cells.Exchange(ref _lastSnapshot, null);
            if (lastSnapshot is not null)
            {
                try
                {
                    Dereference(lastSnapshot);
                }
                catch (Exception)
                {
                }
            }
        }
    }
}
