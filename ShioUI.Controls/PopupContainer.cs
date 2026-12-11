using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using RiceTea.Core.Helpers;

using ShioUI.Controls.Traits;
using ShioUI.Graphics;
using ShioUI.Graphics.Native.Direct2D.Brushes;
using ShioUI.Theme;
using ShioUI.Traits;
using ShioUI.Utils;
using ShioUI.Windows;

namespace ShioUI.Controls;

public sealed partial class PopupContainer : PopupElementBase, IAppendableElementContainer
{
    private static readonly string[] _brushNames = new string[(int)Brush._Last]
    {
        "back",
        "border"
    };

    private readonly D2D1Brush[] _brushes = new D2D1Brush[(int)Brush._Last];
    private readonly UIElementCollection _children;

    public PopupContainer(CoreWindow window) : base(window, "app.control")
    {
        UIElementCollection children = new UIElementCollection(this);
        children.Changed += Children_Changed;
        _children = children;
    }

    protected override void ApplyThemeCore(IThemeResourceProvider provider, ulong framestamp)
    {
        UIElementHelper.ApplyThemeBrushesUnsafe(provider, _brushes, _brushNames, ThemePrefix, (nuint)Brush._Last);
        UIElementHelper.ApplyThemeToElements(provider, _children, framestamp);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddChild(UIElement element) => _children.Add(element);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddChildren(params UIElement[] elements) => _children.AddRange(elements);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddChildren(IEnumerable<UIElement> elements) => _children.AddRange(elements);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RemoveChild(UIElement element) => _children.Remove(element);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderBackground(UIElement element, in RegionalRenderingContext context)
        => RenderBackground(context, UnsafeHelper.AddTypedOffset(ref UnsafeHelper.GetArrayDataReference(_brushes), (nuint)Brush.BackBrush));

    protected override bool IsBackgroundOpaqueCore() => GraphicsUtils.CheckBrushIsSolid(_brushes[(int)Brush.BackBrush]);

    bool IElementContainer.IsBackgroundOpaque(UIElement element) => IsBackgroundOpaque();

    public ContentPageScope EnterContentPageScope() => ContentPageScope.Create(this);

    protected override bool RenderCore(in RegionalRenderingContext context)
    {
        ref D2D1Brush brushesRef = ref UnsafeHelper.GetArrayDataReference(_brushes);
        RenderBackground(context, UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.BackBrush));
        context.DrawBorder(UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.BorderBrush));

        return true;
    }

    IEnumerable<UIElement?> IElementContainer.GetAllElements() => _children;

    IEnumerable<UIElement?> IElementContainer.GetActiveElements() => _children;

    private void Children_Changed(object? sender, EventArgs e) => Window.Refresh();

    protected override void DisposeCore(bool disposing)
    {
        base.DisposeCore(disposing);
        if (disposing)
        {
            DisposeHelper.DisposeAllUnsafe(in UnsafeHelper.GetArrayDataReference(_brushes), (nuint)Brush._Last);
            _children.Dispose();
        }
        SequenceHelper.Clear(_brushes);
    }
}
