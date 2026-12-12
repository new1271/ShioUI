using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;

using RiceTea.Core.Extensions;
using RiceTea.Core.Helpers;

using ShioUI.Extensions;
using ShioUI.Traits;

namespace ShioUI.Utils;

partial class UIElementHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnMouseDownForChildren(IElementContainer container, ref HandleableMouseEventArgs args, ref HitTestData data)
        => DispatchEvent(container.GetActiveElements(), ref args, ref data, args.Location, &OnMouseDownForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnMouseDownForElements<TEnumerable>(TEnumerable elements, ref HandleableMouseEventArgs args, ref HitTestData data)
        where TEnumerable : IEnumerable<UIElement?>
        => DispatchEvent(elements, ref args, ref data, args.Location, &OnMouseDownForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnMouseDownForElementsUnsafe(ref readonly UIElement? elementsRef, int count, ref HandleableMouseEventArgs args, ref HitTestData data)
      => DispatchEventUnsafe(in elementsRef, count, ref args, ref data, args.Location, &OnMouseDownForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void OnMouseDownForElement(UIElement element, ref HandleableMouseEventArgs args, ref HitTestData data)
        => OnMouseDownForElement(element, ref args, ref data, element.Bounds.Contains(args.Location));

    private static void OnMouseDownForElement(UIElement element, ref HandleableMouseEventArgs args, ref HitTestData data, bool isContains)
    {
        if (isContains)
        {
            data.LastHitElement = element;
            if (element is IElementContainer container)
            {
                PointF innerPageLocation = args.Location;
                if (element is IRenderWindow window)
                    innerPageLocation = window.PageToInnerPage(innerPageLocation);
                else
                    innerPageLocation = element.PageToLocal(innerPageLocation);

                HandleableMouseEventArgs innerArgs = new HandleableMouseEventArgs(innerPageLocation, args.Buttons, args.Delta);
                OnMouseDownForChildren(container, ref innerArgs, ref data);
                if (innerArgs.Handled)
                    args.Handle();

                DoGlobalEvent(element, ref args);
                if (ReferenceEquals(data.LastHitElement, element))
                    goto Contains;
            }
            else
            {
                DoGlobalEvent(element, ref args);
                goto Contains;
            }
        }
        else
        {
            OnGlobalMouseDownForElement(element, in UnsafeHelper.As<HandleableMouseEventArgs, MouseEventArgs>(ref args));
        }

        return;

    Contains:
        if (element is IMouseInteractHandler handler)
        {
            HandleableMouseEventArgs relativeArgs = new HandleableMouseEventArgs(element.PageToLocal(args.Location), args.Buttons, args.Delta);
            handler.OnMouseDown(ref relativeArgs);
            if (relativeArgs.Handled)
                args.Handle();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void DoGlobalEvent(UIElement element, ref HandleableMouseEventArgs args)
        {
            if (element is IGlobalMouseInteractHandler globalHandler)
                globalHandler.OnMouseDownGlobally(in UnsafeHelper.As<HandleableMouseEventArgs, MouseEventArgs>(ref args));
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnMouseMoveForChildren(IElementContainer container, in MouseEventArgs args, ref MouseMoveData data)
        => DispatchReadOnlyEvent(container.GetActiveElements(), in args, ref data, args.Location, &OnMouseMoveForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnMouseMoveForElements<TEnumerable>(TEnumerable elements, in MouseEventArgs args, ref MouseMoveData data)
        where TEnumerable : IEnumerable<UIElement?>
        => DispatchReadOnlyEvent(elements, in args, ref data, args.Location, &OnMouseMoveForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnMouseMoveForElementsUnsafe(ref readonly UIElement? elementsRef, int count, in MouseEventArgs args, ref MouseMoveData data)
    => DispatchReadOnlyEventUnsafe(in elementsRef, count, in args, ref data, args.Location, &OnMouseMoveForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void OnMouseMoveForElement(UIElement element, in MouseEventArgs args, ref MouseMoveData data)
        => OnMouseMoveForElement(element, in args, ref data, element.Bounds.Contains(args.Location));

    private static void OnMouseMoveForElement(UIElement element, in MouseEventArgs args, ref MouseMoveData data, bool isContains)
    {
        if (isContains)
        {
            data.LastHitElement = element;
            if (element is IElementContainer container)
            {
                PointF innerPageLocation = args.Location;
                if (element is IRenderWindow window)
                    innerPageLocation = window.PageToInnerPage(innerPageLocation);
                else
                    innerPageLocation = element.PageToLocal(innerPageLocation);

                OnMouseMoveForChildren(container, new MouseEventArgs(innerPageLocation, args.Buttons, args.Delta), ref data);

                DoGlobalEvent(element, args);
                if (ReferenceEquals(data.LastHitElement, element))
                    goto Contains;
            }
            else
            {
                DoGlobalEvent(element, args);
                goto Contains;
            }
        }
        else
            OnGlobalMouseMoveForElement(element, args);
        return;

    Contains:
        if (element is IMouseMoveHandler handler)
            handler.OnMouseMove(new MouseEventArgs(element.PageToLocal(args.Location), args.Buttons, args.Delta));
        if (element is ICursorStateHandler predicator)
            data.CursorType = predicator.Cursor;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void DoGlobalEvent(UIElement element, in MouseEventArgs args)
        {
            if (element is IGlobalMouseMoveHandler globalHandler)
                globalHandler.OnMouseMoveGlobally(in args);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnMouseScrollForChildren(IElementContainer container, ref HandleableMouseEventArgs args, ref HitTestData data)
        => DispatchEvent(container.GetActiveElements(), ref args, ref data, args.Location, &OnMouseScrollForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnMouseScrollForElements<TEnumerable>(TEnumerable elements, ref HandleableMouseEventArgs args, ref HitTestData data)
        where TEnumerable : IEnumerable<UIElement?>
        => DispatchEvent(elements, ref args, ref data, args.Location, &OnMouseScrollForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void OnMouseScrollForElementsUnsafe(ref readonly UIElement? elementsRef, int count, ref HandleableMouseEventArgs args, ref HitTestData data)
        => DispatchEventUnsafe(in elementsRef, count, ref args, ref data, args.Location, &OnMouseScrollForElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void OnMouseScrollForElement(UIElement element, ref HandleableMouseEventArgs args, ref HitTestData data)
        => OnMouseScrollForElement(element, ref args, ref data, element.Bounds.Contains(args.Location));

    private static void OnMouseScrollForElement(UIElement element, ref HandleableMouseEventArgs args, ref HitTestData data, bool isContains)
    {
        if (isContains)
        {
            data.LastHitElement = element;
            if (element is IElementContainer container)
            {
                PointF innerPageLocation = args.Location;
                if (element is IRenderWindow window)
                    innerPageLocation = window.PageToInnerPage(innerPageLocation);
                else
                    innerPageLocation = element.PageToLocal(innerPageLocation);

                HandleableMouseEventArgs innerArgs = new HandleableMouseEventArgs(innerPageLocation, args.Buttons, args.Delta);
                OnMouseScrollForChildren(container, ref innerArgs, ref data);
                if (innerArgs.Handled)
                    args.Handle();

                DoGlobalEvent(element, ref args);
                if (ReferenceEquals(data.LastHitElement, element))
                    goto Contains;
            }
            else
            {
                DoGlobalEvent(element, ref args);
                goto Contains;
            }
        }
        else
        {
            OnGlobalMouseScrollForElement(element, in UnsafeHelper.As<HandleableMouseEventArgs, MouseEventArgs>(ref args));
        }

        return;

    Contains:
        if (element is IMouseScrollHandler handler)
        {
            HandleableMouseEventArgs relativeArgs = new HandleableMouseEventArgs(element.PageToLocal(args.Location), args.Buttons, args.Delta);
            handler.OnMouseScroll(ref relativeArgs);
            if (relativeArgs.Handled)
                args.Handle();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void DoGlobalEvent(UIElement element, ref HandleableMouseEventArgs args)
        {
            if (element is IGlobalMouseScrollHandler globalHandler)
                globalHandler.OnMouseScrollGlobally(in UnsafeHelper.As<HandleableMouseEventArgs, MouseEventArgs>(ref args));
        }
    }
}
