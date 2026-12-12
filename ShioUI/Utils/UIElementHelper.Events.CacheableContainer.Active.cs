using System.Drawing;
using System.Runtime.CompilerServices;

using ShioUI.Caching;
using ShioUI.Traits;

namespace ShioUI.Utils;

partial class UIElementHelper
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchHandleableEventForChildren<TEventArgs>(ICacheableElementContainer container, ref TEventArgs args,
        delegate* managed<UIElement, ref TEventArgs, void> eventHandler) where TEventArgs : struct, IHandleableEventArgs
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchHandleableEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args, eventHandler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren(ICacheableElementContainer container, delegate* managed<UIElement, void> eventHandler)
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchReadOnlyEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, eventHandler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs>(ICacheableElementContainer container, in TEventArgs args,
        delegate* managed<UIElement, in TEventArgs, void> eventHandler) where TEventArgs : struct
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchReadOnlyEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, in args, eventHandler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs>(ICacheableElementContainer container, in TEventArgs args, PointF focusPoint,
        delegate* managed<UIElement, in TEventArgs, bool, void> eventHandler) where TEventArgs : struct
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchReadOnlyEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, in args, focusPoint, eventHandler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs, TData>(ICacheableElementContainer container, in TEventArgs args, ref TData data,
        delegate* managed<UIElement, in TEventArgs, ref TData, void> eventHandler) where TEventArgs : struct
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchReadOnlyEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, in args, ref data, eventHandler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs, TData>(ICacheableElementContainer container, in TEventArgs args, ref TData data, PointF focusPoint,
        delegate* managed<UIElement, in TEventArgs, ref TData, bool, void> eventHandler) where TEventArgs : struct
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchReadOnlyEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, in args, ref data, focusPoint, eventHandler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs>(ICacheableElementContainer container, ref TEventArgs args,
        delegate* managed<UIElement, ref TEventArgs, void> eventHandler) where TEventArgs : struct
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args, eventHandler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs, TData>(ICacheableElementContainer container, ref TEventArgs args, ref TData data,
        delegate* managed<UIElement, ref TEventArgs, ref TData, void> eventHandler) where TEventArgs : struct
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args, ref data, eventHandler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs>(ICacheableElementContainer container, ref TEventArgs args, PointF focusPoint,
        delegate* managed<UIElement, ref TEventArgs, bool, void> eventHandler) where TEventArgs : struct
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args, focusPoint, eventHandler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs, TData>(ICacheableElementContainer container, ref TEventArgs args, ref TData data, PointF focusPoint,
        delegate* managed<UIElement, ref TEventArgs, ref TData, bool, void> eventHandler) where TEventArgs : struct
    {
        using CacheStore<UIElement?>.Scope scope = container.EnterActiveElementsCacheScope();
        DispatchEventUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args, ref data, focusPoint, eventHandler);
    }
}
