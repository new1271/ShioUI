using System.Runtime.CompilerServices;

using RiceTea.Core.Buffers;
using RiceTea.Core.Extensions;
using RiceTea.Core.Helpers;

using ShioUI.Caching;

namespace ShioUI.Windows;

partial class CoreWindow
{
    private static readonly ArrayPool<UIElement?> _elementArrayPool = ArrayPool<UIElement?>.Shared;

    private readonly CacheStore<UIElement?> _activeElementsCacheStore, _allElementsCacheStore;
    private readonly CacheStore<IWindowMessageFilter> _windowMessageFilterStore;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected CacheStore<UIElement?>.Scope EnterActiveElementsCacheScope() => _activeElementsCacheStore.GetLastSnapshot();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected CacheStore<UIElement?>.Scope EnterAllElementsCacheScope() => _allElementsCacheStore.GetLastSnapshot();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static CacheStore<UIElement?>.Body CreateSnapshotForActiveElements(object? owner)
    {
        DebugHelper.ThrowIf(owner is not CoreWindow);
        CoreWindow _this = UnsafeHelper.As<CoreWindow>(owner);
        ArrayPool<UIElement?> pool = _elementArrayPool;
        (UIElement?[] elements, int count) = pool.EnterRentScopeAndCapture(_this.EnumerateActiveElements());
        return new(elements, count);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static CacheStore<UIElement?>.Body CreateSnapshotForElements(object? owner)
    {
        DebugHelper.ThrowIf(owner is not CoreWindow);
        CoreWindow _this = UnsafeHelper.As<CoreWindow>(owner);
        ArrayPool<UIElement?> pool = _elementArrayPool;
        (UIElement?[] elements, int count) = pool.EnterRentScopeAndCapture(_this.EnumerateAllElements());
        return new(elements, count);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void DropSnapshot(object? owner, in CacheStore<UIElement?>.Body body)
    {
        ArrayPool<UIElement?> pool = _elementArrayPool;
        pool.Return(body.Array);
    }
}
