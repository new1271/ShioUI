using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;

using ShioUI.Extensions;
using ShioUI.Traits;

namespace ShioUI.Utils;

partial class UIElementHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseDownForChildren(IElementContainer container, in MouseEventArgs args)
        => DispatchReadOnlyEvent(container.GetActiveElements(), in args, &OnGlobalMouseDownForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseDownForElements<TEnumerable>(TEnumerable elements, in MouseEventArgs args)
        where TEnumerable : IEnumerable<UIElement?>
        => DispatchReadOnlyEvent(elements, in args, &OnGlobalMouseDownForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseDownForElementsUnsafe(ref readonly UIElement? elementsRef, int count, in MouseEventArgs args)
        => DispatchReadOnlyEventUnsafe(in elementsRef, count, in args, &OnGlobalMouseDownForElement);

    public static void OnGlobalMouseDownForElement(UIElement element, in MouseEventArgs args)
    {
        if (element is IElementContainer container)
        {
            PointF innerPageLocation = args.Location;
            if (element is IRenderWindow window)
                innerPageLocation = window.PageToInnerPage(innerPageLocation);
            else
                innerPageLocation = element.PageToLocal(innerPageLocation);

            OnGlobalMouseDownForChildren(container, new MouseEventArgs(innerPageLocation, args.Buttons, args.Delta));
        }
        if (element is IGlobalMouseInteractHandler globalHandler)
            globalHandler.OnMouseDownGlobally(in args);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseUpForChildren(IElementContainer container, in MouseEventArgs args)
        => DispatchReadOnlyEvent(container.GetActiveElements(), in args, &OnGlobalMouseUpForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseUpForElements<TEnumerable>(TEnumerable elements, in MouseEventArgs args)
        where TEnumerable : IEnumerable<UIElement?>
        => DispatchReadOnlyEvent(elements, in args, &OnGlobalMouseUpForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseUpForElementsUnsafe(ref readonly UIElement? elementsRef, int count, in MouseEventArgs args)
        => DispatchReadOnlyEventUnsafe(in elementsRef, count, in args, &OnGlobalMouseUpForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void OnGlobalMouseUpForElement(UIElement element, in MouseEventArgs args)
    {
        if (element is IElementContainer container)
        {
            PointF innerPageLocation = args.Location;
            if (element is IRenderWindow window)
                innerPageLocation = window.PageToInnerPage(innerPageLocation);
            else
                innerPageLocation = element.PageToLocal(innerPageLocation);

            OnGlobalMouseUpForChildren(container, new MouseEventArgs(innerPageLocation, args.Buttons, args.Delta));
        }
        if (element is IGlobalMouseInteractHandler globalHandler)
            globalHandler.OnMouseUpGlobally(in args);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseMoveForChildren(IElementContainer container, in MouseEventArgs args)
        => DispatchReadOnlyEvent(container.GetActiveElements(), in args, &OnGlobalMouseMoveForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseMoveForElements<TEnumerable>(TEnumerable elements, in MouseEventArgs args)
        where TEnumerable : IEnumerable<UIElement?>
        => DispatchReadOnlyEvent(elements, in args, &OnGlobalMouseMoveForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseMoveForElementsUnsafe(ref readonly UIElement? elementsRef, int count, in MouseEventArgs args)
        => DispatchReadOnlyEventUnsafe(in elementsRef, count, in args, &OnGlobalMouseMoveForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void OnGlobalMouseMoveForElement(UIElement element, in MouseEventArgs args)
    {
        if (element is IElementContainer container)
        {
            PointF innerPageLocation = args.Location;
            if (element is IRenderWindow window)
                innerPageLocation = window.PageToInnerPage(innerPageLocation);
            else
                innerPageLocation = element.PageToLocal(innerPageLocation);

            OnGlobalMouseMoveForChildren(container, new MouseEventArgs(innerPageLocation, args.Buttons, args.Delta));
        }
        if (element is IGlobalMouseMoveHandler globalHandler)
            globalHandler.OnMouseMoveGlobally(in args);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseScrollForChildren(IElementContainer container, in MouseEventArgs args)
        => DispatchReadOnlyEvent(container.GetActiveElements(), in args, &OnGlobalMouseScrollForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseScrollForElements<TEnumerable>(TEnumerable elements, in MouseEventArgs args)
        where TEnumerable : IEnumerable<UIElement?>
        => DispatchReadOnlyEvent(elements, in args, &OnGlobalMouseScrollForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnGlobalMouseScrollForElementsUnsafe(ref readonly UIElement? elementsRef, int count, in MouseEventArgs args)
        => DispatchReadOnlyEventUnsafe(in elementsRef, count, in args, &OnGlobalMouseScrollForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void OnGlobalMouseScrollForElement(UIElement element, in MouseEventArgs args)
    {
        if (element is IElementContainer container)
        {
            PointF innerPageLocation = args.Location;
            if (element is IRenderWindow window)
                innerPageLocation = window.PageToInnerPage(innerPageLocation);
            else
                innerPageLocation = element.PageToLocal(innerPageLocation);

            OnGlobalMouseScrollForChildren(container, new MouseEventArgs(innerPageLocation, args.Buttons, args.Delta));
        }
        if (element is IGlobalMouseScrollHandler globalHandler)
            globalHandler.OnMouseScrollGlobally(in args);
    }
}
