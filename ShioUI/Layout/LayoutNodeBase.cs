using System.Runtime.CompilerServices;
using System.Threading;

using RiceTea.Core;
using RiceTea.Core.Threading;

namespace ShioUI.Layout;

public abstract class LayoutNodeBase
{
    private static int _identifierCounter = 0;

    private readonly int _identifier;

    protected LayoutNodeBase() => _identifier = Atomics.Increment(ref _identifierCounter);

    public int NodeId
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _identifier;
    }

    public override int GetHashCode() => _identifier;

    public abstract void ClearCache();
}

public abstract class LayoutNodeBase<T> : LayoutNodeBase where T : unmanaged
{
    private StateTiny.SingleWriter<(ulong Framestamp, T Result)> _cache;
    private nuint _writeBarrier;

    protected LayoutNodeBase() : base() { }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal T ComputeInternal(in LayoutContext context)
    {
        ulong framestamp = context.Framestamp;
        (ulong cachedFramestamp, T cachedResult) = _cache.Value;
        if (cachedFramestamp == framestamp)
            return cachedResult;
        T result = ComputeCore(context);
        WriteCache(framestamp, result);
        return result;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal (T Result, bool Cached) ComputeInternalWithCached(in LayoutContext context)
    {
        ulong framestamp = context.Framestamp;
        (ulong cachedFramestamp, T cachedResult) = _cache.Value;
        if (cachedFramestamp == framestamp)
            return (Result: cachedResult, Cached: true);
        T result = ComputeCore(context);
        WriteCache(framestamp, result);
        return (Result: result, Cached: false);
    }

    protected abstract T ComputeCore(in LayoutContext context);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EnterWriteBarrier()
    {
        ref nuint barrierRef = ref _writeBarrier;

        if (Atomics.CompareExchange(ref barrierRef, 1, 0) != 0)
        {
            SpinWait spinWait = new();
            do
            {
                spinWait.SpinOnce();
            } while (Atomics.CompareExchange(ref barrierRef, 1, 0) != 0);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void LeaveWriteBarrier() 
        => Atomics.Write(ref _writeBarrier, 0);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void WriteCache(ulong framestamp, T result)
    {
        EnterWriteBarrier();
        try
        {
            _cache.Value = (framestamp, result);
        }
        finally
        {
            LeaveWriteBarrier();
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public override void ClearCache()
    {
        EnterWriteBarrier();
        try
        {
            _cache.Value = default;
        }
        finally
        {
            LeaveWriteBarrier();
        }
    }
}
