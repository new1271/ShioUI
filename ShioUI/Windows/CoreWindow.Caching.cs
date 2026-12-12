using System.Runtime.CompilerServices;

using RiceTea.Core.Buffers;
using RiceTea.Core.Extensions;
using RiceTea.Core.Helpers;

using ShioUI.Caching;
using ShioUI.Traits;

namespace ShioUI.Windows;

partial class CoreWindow : ICacheableElementContainer
{
    private static readonly ArrayPool<UIElement?> _elementArrayPool = ArrayPool<UIElement?>.Shared;

    private readonly CacheStore<UIElement?> _activeElementsCacheStore, _allElementsCacheStore;
    private readonly CacheStore<IWindowMessageFilter> _windowMessageFilterStore;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected CacheStore<UIElement?>.Scope EnterActiveElementsCacheScope() => _activeElementsCacheStore.EnterScope();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected CacheStore<UIElement?>.Scope EnterAllElementsCacheScope() => _allElementsCacheStore.EnterScope();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static CacheStore<UIElement?>.Body CreateCacheBodyForActiveElements(object? owner)
    {
        DebugHelper.ThrowIf(owner is not CoreWindow);
        CoreWindow _this = UnsafeHelper.As<CoreWindow>(owner);
        ArrayPool<UIElement?> pool = _elementArrayPool;
        (UIElement?[] elements, int count) = pool.EnterRentScopeAndCapture(_this.EnumerateActiveElements());
        return new(elements, count);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static CacheStore<UIElement?>.Body CreateCacheBodyForElements(object? owner)
    {
        DebugHelper.ThrowIf(owner is not CoreWindow);
        CoreWindow _this = UnsafeHelper.As<CoreWindow>(owner);
        ArrayPool<UIElement?> pool = _elementArrayPool;
        (UIElement?[] elements, int count) = pool.EnterRentScopeAndCapture(_this.EnumerateAllElements());
        return new(elements, count);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void DestroyCacheBody(object? owner, in CacheStore<UIElement?>.Body body)
    {
        ArrayPool<UIElement?> pool = _elementArrayPool;
        pool.Return(body.Array);
    }

    CacheStore<UIElement?>.Scope ICacheableElementContainer.EnterActiveElementsCacheScope()
        => EnterActiveElementsCacheScope();

    CacheStore<UIElement?>.Scope ICacheableElementContainer.EnterAllElementsCacheScope() 
        => EnterAllElementsCacheScope();
}
