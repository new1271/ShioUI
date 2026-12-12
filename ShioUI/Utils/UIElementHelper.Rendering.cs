using System.Collections.Generic;
using System.Runtime.CompilerServices;

using RiceTea.Core.Buffers;
using RiceTea.Core.Extensions;
using RiceTea.Core.Helpers;
using RiceTea.Core.Structures;

using ShioUI.Graphics;
using ShioUI.Graphics.Native.Direct2D;
using ShioUI.Internals;
using ShioUI.Traits;

namespace ShioUI.Utils;

partial class UIElementHelper
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static RenderResult RenderChildren(ICacheableElementContainer container, in RegionalRenderingContext context, in RenderInformation information)
    {
        using var scope = container.EnterActiveElementsCacheScope();
        return RenderElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, context, information);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RenderResult RenderChildren(IElementContainer container, in RegionalRenderingContext context, in RenderInformation information)
    {
        if (container is ICacheableElementContainer cacheable)
            return RenderChildren(cacheable, context, information);
        else
            return RenderElements(container.GetActiveElements(), context, information);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RenderResult RenderElements<TEnumerable>(TEnumerable elements, in RegionalRenderingContext context, in RenderInformation information) where TEnumerable : IEnumerable<UIElement?>
    {
        using ArrayPool<UIElement?>.RentScope scope = ArrayPool<UIElement?>.Shared.EnterRentScopeAndCapture(elements);
        return RenderElementsCore(in scope.GetReferenceOfFirstElement(), MathHelper.MakeUnsigned(scope.Count), context, information);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RenderResult RenderElementsUnsafe(ref readonly UIElement? elementsRef, int count, in RegionalRenderingContext context, in RenderInformation information)
        => RenderElementsCore(in elementsRef, MathHelper.MakeUnsigned(count), context, information);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static RenderResult RenderElementsCore(ref readonly UIElement? elementArrayRef, nuint length, in RegionalRenderingContext context, in RenderInformation information)
    {
        RenderResult result = RenderResult.Successed;

        int i;
        for (i = 0; length >= 4; length -= 4, i += 4)
        {
            RenderResult result1, result2, result3, result4;
            result1 = RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i), context, information);
            result2 = RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i + 1), context, information);
            result3 = RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i + 2), context, information);
            result4 = RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i + 3), context, information);
            result |= (result1 | result2) | (result3 | result4);
            if (result.ShouldImmediatelyReturn())
                return result;
        }

        switch (length)
        {
            case 3:
                {
                    RenderResult result1, result2, result3;
                    result1 = RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i), context, information);
                    result2 = RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i + 1), context, information);
                    result3 = RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i + 2), context, information);
                    return (result | result1) | (result2 | result3);
                }
            case 2:
                {
                    RenderResult result1, result2;
                    result1 = RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i), context, information);
                    result2 = RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i + 1), context, information);
                    return result | (result1 | result2);
                }
            case 1:
                return result | RenderElement(UnsafeHelper.AddTypedOffsetAsReadOnly(in elementArrayRef, i), context, information);
        }
        return result;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RenderResult RenderElement(UIElement? element, in RegionalRenderingContext context, in RenderInformation information)
    {
        if (element is null)
            goto Tail;

        if (element.CheckThemeOutdated(information.ThemeFramestamp))
            return RenderResult.ThemeDesync;

        if (element.CheckLayoutOutdated(information.LayoutFramestamp))
            return RenderResult.LayoutDesync;

        if (information.IgnoreNeedRefresh || context.IsForceRendering || element.NeedRefresh())
        {
            bool isOpaque = element.IsBackgroundOpaque();
            ClearTypeSwitcher.SetClearType(context.DeviceContext, isOpaque);
            using RegionalRenderingContext elementContext = context.WithPixelAlignedClip((RectF)element.Bounds, D2D1AntialiasMode.Aliased, isOpaque, out _);
            element.Render(elementContext, information.CurrentRenderFramestamp);
            if (element is IElementContainer container)
            {
                if (element is IRenderWindow window)
                    return window.RenderPage(elementContext.WithEmptyDirtyCollector(), information with { IgnoreNeedRefresh = true });
                else
                    return RenderChildren(container, elementContext.WithEmptyDirtyCollector(), information with { IgnoreNeedRefresh = true });
            }
        }
        else
        {
            RenderResult result = RenderResult.RenderDesync &
                (RenderResult)(MathHelper.BooleanToUInt32(element.TrySyncRenderFramestamp(information.LastRenderFramestamp, information.CurrentRenderFramestamp)) - 1U);

            if (element is IElementContainer container)
            {
                bool isOpaque = element.IsBackgroundOpaque();
                ClearTypeSwitcher.SetClearType(context.DeviceContext, isOpaque);

                using RegionalRenderingContext elementContext = context.WithPixelAlignedClip((RectF)element.Bounds, D2D1AntialiasMode.Aliased, isOpaque, out _);
                result = (RenderResult)MathHelper.Max((uint)result,
                    element is IRenderWindow window ?
                        (uint)window.RenderPage(elementContext, information) :
                        (uint)RenderChildren(container, elementContext, information));
            }
            return result;
        }

    Tail:
        return RenderResult.Successed;
    }
}
