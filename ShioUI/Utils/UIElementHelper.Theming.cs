using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using RiceTea.Core.Extensions;
using RiceTea.Core.Helpers;

using ShioUI.Graphics.Native.Direct2D.Brushes;
using ShioUI.Theme;
using ShioUI.Traits;

namespace ShioUI.Utils;

partial class UIElementHelper
{
    public static void ApplyThemeBrushes(IThemeResourceProvider provider, D2D1Brush?[] brushes, string[] nodes)
    {
        int length = brushes.Length;
        if (length != nodes.Length)
            throw new ArgumentException("The length of " + nameof(nodes) + " must equals to the length of " + nameof(brushes) + " !");
        if (length <= 0)
            return;
        ApplyThemeBrushesUnsafe(provider, brushes, nodes, (nuint)length);
    }

    public static void ApplyThemeBrushes(IThemeResourceProvider provider, D2D1Brush?[] brushes, string[] nodes, string nodePrefix)
    {
        int length = brushes.Length;
        if (length != nodes.Length)
            throw new ArgumentException("The length of " + nameof(nodes) + " must equals to the length of " + nameof(brushes) + " !");
        if (length <= 0)
            return;
        ApplyThemeBrushesUnsafe(provider, brushes, nodes, nodePrefix, (nuint)length);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplyThemeBrushesUnsafe(IThemeResourceProvider provider, D2D1Brush?[] brushes, string[] nodes, nuint length)
    {
        ref D2D1Brush? brushesRef = ref UnsafeHelper.GetArrayDataReference(brushes);
        ref readonly string nodesRef = ref UnsafeHelper.GetArrayDataReference(nodes);
        int i;
        for (i = 0; length >= 4; length -= 4, i += 4)
        {
            ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i), UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i));
            ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 1), UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 1));
            ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 2), UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 2));
            ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 3), UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 3));
        }
        switch (length)
        {
            case 3:
                ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 2), UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 2));
                goto case 2;
            case 2:
                ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 1), UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 1));
                goto case 1;
            case 1:
                ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i), UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i));
                break;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplyThemeBrushesUnsafe(IThemeResourceProvider provider, D2D1Brush?[] brushes, string[] nodes, string nodePrefix, nuint length)
    {
        ref D2D1Brush? brushesRef = ref UnsafeHelper.GetArrayDataReference(brushes);
        ref readonly string nodesRef = ref UnsafeHelper.GetArrayDataReference(nodes);
        int i;
        for (i = 0; length >= 4; length -= 4, i += 4)
        {
            ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i), nodePrefix + "." + UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i));
            ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 1), nodePrefix + "." + UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 1));
            ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 2), nodePrefix + "." + UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 2));
            ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 3), nodePrefix + "." + UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 3));
        }
        switch (length)
        {
            case 3:
                ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 2), nodePrefix + "." + UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 2));
                goto case 2;
            case 2:
                ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i + 1), nodePrefix + "." + UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i + 1));
                goto case 1;
            case 1:
                ApplyThemeBrush(provider, ref UnsafeHelper.AddTypedOffset(ref brushesRef, i), nodePrefix + "." + UnsafeHelper.AddTypedOffsetAsReadOnly(in nodesRef, i));
                break;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplyThemeBrush(IThemeResourceProvider provider, ref D2D1Brush? brushRef, string node, string nodePrefix)
        => ApplyThemeBrush(provider, ref brushRef, nodePrefix + "." + node);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplyThemeBrush(IThemeResourceProvider provider, ref D2D1Brush? brushRef, string node)
        => DisposeHelper.SwapDispose(ref brushRef, provider.TryGetBrush(node, out D2D1Brush? result) ? result.Clone() : null);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplyThemeToElement(UIElement? element, in ApplyThemeInformation information)
        => element?.ApplyTheme(information);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ApplyThemeToElementIfNeeded(UIElement? element, in ApplyThemeInformation information)
        => element?.ApplyThemeIfNeeded(information);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void ApplyThemeToChildren(ICacheableElementContainer container, in ApplyThemeInformation information)
        => DispatchReadOnlyEventForChildren(container, information, &ApplyThemeToElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void ApplyThemeToChildrenIfNeeded(ICacheableElementContainer container, in ApplyThemeInformation information)
        => DispatchReadOnlyEventForChildren(container, information, &ApplyThemeToElementIfNeeded);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void ApplyThemeToChildren(IElementContainer container, in ApplyThemeInformation information)
        => DispatchReadOnlyEventForChildren(container, information, &ApplyThemeToElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void ApplyThemeToChildrenIfNeeded(IElementContainer container, in ApplyThemeInformation information)
        => DispatchReadOnlyEventForChildren(container, information, &ApplyThemeToElementIfNeeded);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void ApplyThemeToElements<TEnumerable>(TEnumerable elements, in ApplyThemeInformation information)
        where TEnumerable : IEnumerable<UIElement?>
        => DispatchReadOnlyEvent(elements, information, &ApplyThemeToElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void ApplyThemeToElementsUnsafe(ref readonly UIElement? elementsRef, int count, in ApplyThemeInformation information)
        => DispatchReadOnlyEventUnsafe(in elementsRef, count, information, &ApplyThemeToElement);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void ApplyThemeToElementsIfNeeded<TEnumerable>(TEnumerable elements, in ApplyThemeInformation information)
        where TEnumerable : IEnumerable<UIElement?>
        => DispatchReadOnlyEvent(elements, information, &ApplyThemeToElementIfNeeded);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void ApplyThemeToElementsIfNeededUnsafe(ref readonly UIElement? elementsRef, int count, in ApplyThemeInformation information)
        => DispatchReadOnlyEventUnsafe(in elementsRef, count, information, &ApplyThemeToElementIfNeeded);
}
