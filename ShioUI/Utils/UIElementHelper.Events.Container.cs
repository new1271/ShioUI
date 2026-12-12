using System.Drawing;
using System.Runtime.CompilerServices;

using ShioUI.Traits;

namespace ShioUI.Utils;

partial class UIElementHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchHandleableEventForChildren<TEventArgs>(IElementContainer container, ref TEventArgs args,
        delegate* managed<UIElement, ref TEventArgs, void> eventHandler) where TEventArgs : struct, IHandleableEventArgs
        => DispatchHandleableEvent(container.GetActiveElements(), ref args, eventHandler);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren(IElementContainer container, delegate* managed<UIElement, void> eventHandler)
        => DispatchReadOnlyEvent(container.GetActiveElements(), eventHandler);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs>(IElementContainer container, in TEventArgs args,
        delegate* managed<UIElement, in TEventArgs, void> eventHandler) where TEventArgs : struct
        => DispatchReadOnlyEvent(container.GetActiveElements(), in args, eventHandler);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs>(IElementContainer container, in TEventArgs args, PointF focusPoint,
        delegate* managed<UIElement, in TEventArgs, bool, void> eventHandler) where TEventArgs : struct
        => DispatchReadOnlyEvent(container.GetActiveElements(), in args, focusPoint, eventHandler);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs, TData>(IElementContainer container, in TEventArgs args, ref TData data,
        delegate* managed<UIElement, in TEventArgs, ref TData, void> eventHandler) where TEventArgs : struct
        => DispatchReadOnlyEvent(container.GetActiveElements(), in args, ref data, eventHandler);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchReadOnlyEventForChildren<TEventArgs, TData>(IElementContainer container, in TEventArgs args, ref TData data, PointF focusPoint,
        delegate* managed<UIElement, in TEventArgs, ref TData, bool, void> eventHandler) where TEventArgs : struct
        => DispatchReadOnlyEvent(container.GetActiveElements(), in args, ref data, focusPoint, eventHandler);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs>(IElementContainer container, ref TEventArgs args,
        delegate* managed<UIElement, ref TEventArgs, void> eventHandler) where TEventArgs : struct
        => DispatchEvent(container.GetActiveElements(), ref args, eventHandler);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs, TData>(IElementContainer container, ref TEventArgs args, ref TData data,
        delegate* managed<UIElement, ref TEventArgs, ref TData, void> eventHandler) where TEventArgs : struct
        => DispatchEvent(container.GetActiveElements(), ref args, ref data, eventHandler);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs>(IElementContainer container, ref TEventArgs args, PointF focusPoint,
        delegate* managed<UIElement, ref TEventArgs, bool, void> eventHandler) where TEventArgs : struct
        => DispatchEvent(container.GetActiveElements(), ref args, focusPoint, eventHandler);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void DispatchEventForChildren<TEventArgs, TData>(IElementContainer container, ref TEventArgs args, ref TData data, PointF focusPoint,
        delegate* managed<UIElement, ref TEventArgs, ref TData, bool, void> eventHandler) where TEventArgs : struct
        => DispatchEvent(container.GetActiveElements(), ref args, ref data, focusPoint, eventHandler);
}
