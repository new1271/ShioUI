using System.Drawing;
using System.Runtime.CompilerServices;

using ShioUI.Traits;

namespace ShioUI.Utils;

partial class UIElementHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchHandleableEventForChildren<TEventArgs>(IElementContainer container, ref TEventArgs args,
        delegate* managed<UIElement, ref TEventArgs, void> eventHandler) where TEventArgs : struct, IHandleableEventArgs
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchHandleableEventForChildren(cacheable, ref args, eventHandler);
        else
            DispatchHandleableEvent(container.GetActiveElements(), ref args, eventHandler);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren(IElementContainer container, delegate* managed<UIElement, void> eventHandler)
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchReadOnlyEventForChildren(cacheable, eventHandler);
        else
            DispatchReadOnlyEvent(container.GetActiveElements(), eventHandler);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs>(IElementContainer container, in TEventArgs args,
        delegate* managed<UIElement, in TEventArgs, void> eventHandler) where TEventArgs : struct
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchReadOnlyEventForChildren(cacheable, in args, eventHandler);
        else
            DispatchReadOnlyEvent(container.GetActiveElements(), in args, eventHandler);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs>(IElementContainer container, in TEventArgs args, PointF focusPoint,
        delegate* managed<UIElement, in TEventArgs, bool, void> eventHandler) where TEventArgs : struct
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchReadOnlyEventForChildren(cacheable, in args, focusPoint, eventHandler);
        else
            DispatchReadOnlyEvent(container.GetActiveElements(), in args, focusPoint, eventHandler);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs, TData>(IElementContainer container, in TEventArgs args, ref TData data,
        delegate* managed<UIElement, in TEventArgs, ref TData, void> eventHandler) where TEventArgs : struct
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchReadOnlyEventForChildren(cacheable, in args, ref data, eventHandler);
        else
            DispatchReadOnlyEvent(container.GetActiveElements(), in args, ref data, eventHandler);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs, TData>(IElementContainer container, in TEventArgs args, ref TData data, PointF focusPoint,
        delegate* managed<UIElement, in TEventArgs, ref TData, bool, void> eventHandler) where TEventArgs : struct
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchReadOnlyEventForChildren(cacheable, in args, ref data, focusPoint, eventHandler);
        else
            DispatchReadOnlyEvent(container.GetActiveElements(), in args, ref data, focusPoint, eventHandler);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs>(IElementContainer container, ref TEventArgs args,
        delegate* managed<UIElement, ref TEventArgs, void> eventHandler) where TEventArgs : struct
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchEventForChildren(cacheable, ref args, eventHandler);
        else
            DispatchEvent(container.GetActiveElements(), ref args, eventHandler);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs, TData>(IElementContainer container, ref TEventArgs args, ref TData data,
        delegate* managed<UIElement, ref TEventArgs, ref TData, void> eventHandler) where TEventArgs : struct
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchEventForChildren(cacheable, ref args, ref data, eventHandler);
        else
            DispatchEvent(container.GetActiveElements(), ref args, ref data, eventHandler);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs>(IElementContainer container, ref TEventArgs args, PointF focusPoint,
        delegate* managed<UIElement, ref TEventArgs, bool, void> eventHandler) where TEventArgs : struct
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchEventForChildren(cacheable, ref args, focusPoint, eventHandler);
        else
            DispatchEvent(container.GetActiveElements(), ref args, focusPoint, eventHandler);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs, TData>(IElementContainer container, ref TEventArgs args, ref TData data, PointF focusPoint,
        delegate* managed<UIElement, ref TEventArgs, ref TData, bool, void> eventHandler) where TEventArgs : struct
    {
        if (container is ICacheableElementContainer cacheable)
            DispatchEventForChildren(cacheable, ref args, ref data, focusPoint, eventHandler);
        else
            DispatchEvent(container.GetActiveElements(), ref args, ref data, focusPoint, eventHandler);
    }
}
