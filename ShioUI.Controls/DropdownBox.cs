using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;

using InlineMethod;

using RiceTea.Core;
using RiceTea.Core.Collections;
using RiceTea.Core.Extensions;
using RiceTea.Core.Helpers;
using RiceTea.Core.Structures;

using ShioUI.Controls.Internals;
using ShioUI.Graphics;
using ShioUI.Graphics.Native.Direct2D;
using ShioUI.Graphics.Native.Direct2D.Brushes;
using ShioUI.Graphics.Native.DirectWrite;
using ShioUI.Layout;
using ShioUI.Theme;
using ShioUI.Traits;
using ShioUI.Utils;

namespace ShioUI.Controls;

public sealed partial class DropdownBox : UIElement, IMouseInteractHandler, IMouseTrackHandler
{
    private static readonly string[] _brushNames = new string[(int)Brush._Last]
    {
        "back",
        "back.disabled",
        "back.hovered",
        "border",
        "border.hovered",
        "border.pressed",
        "fore",
        "button",
        "button.hovered",
        "button.pressed",
    };

    private readonly D2D1Brush[] _brushes = new D2D1Brush[(int)Brush._Last];
    private readonly LayoutNode?[] _autoLayoutDefinitions = new LayoutNode?[1];
    private readonly SyncList<string, ObservableList<string>> _items;
    private readonly Lock _selectedIndexLock = new Lock();

    private DWriteTextLayout? _layout;
    private string? _fontName;
    private string _text;
    private ButtonTriState _state = ButtonTriState.None;
    private long _rawUpdateFlags;
    private float _fontSize;
    private uint _enabled;
    private int _selectedIndex, _dropDownListVisibleCount;
    private bool _isPressed, _isHovered;

    public DropdownBox(IElementContainer parent) : base(parent, "app.dropdownBox")
    {
        ObservableList<string> items = new ObservableList<string>();
        _items = new SyncList<string, ObservableList<string>>(items);
        _text = string.Empty;
        _selectedIndex = -1;
        _dropDownListVisibleCount = 10;
        _enabled = Booleans.TrueInt;
        _fontSize = UIConstants.BoxFontSize;
        _rawUpdateFlags = -1L;

        items.Updated += OnItemsUpdated;
    }

    private void OnItemsUpdated(object? sender, EventArgs e)
    {
        if (sender is not ObservableList<string> items)
            return;
        IList<string> unwrappedItems = items.GetUnderlyingList();

        lock (_selectedIndexLock)
        {
            int count = unwrappedItems.Count, selectedIndex = Atomics.Read(ref _selectedIndex);
            string text;
            if (count <= 0 || selectedIndex < 0)
            {
                selectedIndex = -1;
                text = string.Empty;
            }
            else
            {
                selectedIndex = MathHelper.Min(selectedIndex, count - 1);
                text = unwrappedItems[selectedIndex];
            }

            Atomics.Write(ref _selectedIndex, selectedIndex);
            Text = text;
        }
    }

    protected override void ApplyThemeCore(in ApplyThemeInformation information)
    {
        IThemeResourceProvider provider = information.ResourceProvider;

        UIElementHelper.ApplyThemeBrushesUnsafe(provider, _brushes, _brushNames, ThemePrefix, (nuint)Brush._Last);
        _fontName = provider.FontName;
        DisposeHelper.SwapDisposeAtomic(ref _layout);
        Update(RenderObjectUpdateFlags.Format);
    }

    [Inline(InlineBehavior.Remove)]
    private void Update(RenderObjectUpdateFlags flags)
    {
        Atomics.Or(ref _rawUpdateFlags, (long)flags);
        Update();
    }

    [Inline(InlineBehavior.Remove)]
    private RenderObjectUpdateFlags GetAndCleanRenderObjectUpdateFlags()
        => (RenderObjectUpdateFlags)Interlocked.Exchange(ref _rawUpdateFlags, default);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private DWriteTextLayout? GetTextLayout(RenderObjectUpdateFlags flags)
    {
        DWriteTextLayout? layout = Interlocked.Exchange(ref _layout, null);

        if ((flags & RenderObjectUpdateFlags.Layout) == RenderObjectUpdateFlags.Layout)
        {
            DWriteTextFormat? format = layout;
            if (CheckFormatIsNotAvailable(format, flags))
            {
                format = TextFormatHelper.CreateTextFormat(TextAlignment.MiddleLeft, NullSafetyHelper.ThrowIfNull(_fontName), _fontSize);
                format.WordWrapping = DWriteWordWrapping.NoWrap;
                DWriteInlineObject trimmingSign = SharedResources.DWriteFactory.CreateEllipsisTrimmingSign(format);
                format.SetTrimming(new DWriteTrimming() { Granularity = DWriteTrimmingGranularity.Character }, trimmingSign);
                trimmingSign.Dispose();
            }
            string text = _text;
            if (StringHelper.IsNullOrEmpty(text))
                layout = null;
            else
                layout = SharedResources.DWriteFactory.CreateTextLayout(text, format);
            format.Dispose();
        }
        return layout;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool CheckFormatIsNotAvailable([NotNullWhen(false)] DWriteTextFormat? format, RenderObjectUpdateFlags flags)
    {
        if (format is null || format.IsDisposed)
            return true;
        if ((flags & RenderObjectUpdateFlags.Format) == RenderObjectUpdateFlags.Format)
        {
            format.Dispose();
            return true;
        }
        return false;
    }

    protected override bool IsBackgroundOpaqueCore()
    {
        ref D2D1Brush brushesRef = ref UnsafeHelper.GetArrayDataReference(_brushes);
        D2D1Brush backBrush;
        if (Enabled)
        {
            DebugHelper.ThrowUnless((nuint)Brush.BackBrush + 2 == (nuint)Brush.BackHoveredBrush);
            backBrush = UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.BackBrush + 2 * MathHelper.BooleanToNativeUnsigned(_isHovered));
        }
        else
            backBrush = UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.BackDisabledBrush);
        return GraphicsUtils.CheckBrushIsSolid(backBrush);
    }

    protected override bool RenderCore(in RegionalRenderingContext context)
    {
        DWriteTextLayout? layout = GetTextLayout(GetAndCleanRenderObjectUpdateFlags());
        ref D2D1Brush brushesRef = ref UnsafeHelper.GetArrayDataReference(_brushes);
        D2D1Brush backBrush, borderBrush;
        if (Enabled)
        {
            bool isHovered = _isHovered, isPressed = _isPressed;

            DebugHelper.ThrowUnless((nuint)Brush.BackBrush + 2 == (nuint)Brush.BackHoveredBrush);
            backBrush = UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.BackBrush + 2 * MathHelper.BooleanToNativeUnsigned(isHovered));
            borderBrush = UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.BorderBrush +
                MathHelper.BooleanToNativeUnsigned(isHovered) + MathHelper.BooleanToNativeUnsigned(isPressed & isHovered));
        }
        else
        {
            backBrush = UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.BackDisabledBrush);
            borderBrush = UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.BorderBrush);
        }
        RenderBackground(context, backBrush);
        SizeF renderSize = context.Size;
        float borderWidth = context.DefaultBorderWidth;
        float buttonWidth = renderSize.Height - borderWidth * 2.0f;
        RectF buttonRect = RectF.FromXYWH(renderSize.Width - renderSize.Height, borderWidth, buttonWidth, buttonWidth);
        if (layout is not null)
        {
            float xOffset = borderWidth + 2;
            RectF layoutRect = RectF.FromXYWH(xOffset, borderWidth, renderSize.Width - renderSize.Height, renderSize.Height - borderWidth);
            if (layoutRect.IsValid)
            {
                layout.MaxHeight = layoutRect.Height;
                layout.MaxWidth = layoutRect.Width;
                using RenderingClipScope scope = context.PushAxisAlignedClip(layoutRect, D2D1AntialiasMode.Aliased);
                context.DrawTextLayout(layoutRect.Location, layout, UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.TextBrush), D2D1DrawTextOptions.Clip);
            }
            DisposeHelper.NullSwapOrDispose(ref _layout, layout);
        }
        using (RenderingClipScope scope = context.PushAxisAlignedClip(buttonRect, D2D1AntialiasMode.Aliased))
        {
            RenderBackground(context, backBrush);
            ButtonTriState state = _state;
            D2D1Brush buttonBrush = UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.DropdownButtonBrush + (state > ButtonTriState.Pressed ? 0u : (nuint)state));
            FontIconResources.Instance.DrawDropDownButton(context, (RectangleF)buttonRect, buttonBrush);
        }
        context.DrawBorder(borderBrush);
        return true;
    }

    void IMouseInteractHandler.OnMouseDown(ref HandleableMouseEventArgs args)
    {
        if (!Enabled || !args.Buttons.HasFlagFast(MouseButtons.LeftButton))
            return;

        _isPressed = true;
        _state = ButtonTriState.Pressed;
        Update();

        if (_items.Count <= 0)
            return;

        List list = new List(this);
        list.ItemClicked += OnItemClicked;
        RootWindow.ChangeOverlayElement(list);
    }

    void IMouseInteractHandler.OnMouseUp(in MouseEventArgs args)
    {
        if (!Enabled || !args.Buttons.HasFlagFast(MouseButtons.LeftButton))
            return;

        _isPressed = false;
        if (_state != ButtonTriState.Pressed)
            return;
        Size size = Size;
        RectangleF buttonRect = new RectangleF(size.Width - size.Height + 1, 1, size.Height - 2, size.Height - 2);
        _state = buttonRect.Contains(args.Location) ? ButtonTriState.Hovered : ButtonTriState.None;
        Update();
    }

    void IMouseTrackHandler.OnMouseMove(in MouseEventArgs args)
    {
        if (!Enabled)
            return;

        bool newHovered;
        ButtonTriState newButtonState;
        (int width, int height) = Size;

        newHovered = true;
        if (_isPressed)
        {
            newButtonState = ButtonTriState.Pressed;
            goto Update;
        }

        RectangleF buttonRect = new RectangleF(width - height + 1, 1, height - 2, height - 2);
        newButtonState = buttonRect.Contains(args.Location) ? ButtonTriState.Hovered : ButtonTriState.None;

    Update:
        if (_state == newButtonState && _isHovered == newHovered)
            return;
        _state = newButtonState;
        _isHovered = newHovered;
        Update();
    }

    void IMouseTrackHandler.OnMouseLeave(in MouseEventArgs args)
    {
        if (!Enabled)
            return;

        const bool NewHovered = false;
        const ButtonTriState NewButtonState = ButtonTriState.None;

        if (_state == NewButtonState && _isHovered == NewHovered)
            return;
        _state = NewButtonState;
        _isHovered = NewHovered;
        Update();
    }

    private void OnItemClicked(object? sender, int selectedIndex)
    {
        if (sender is not List dropdownList)
            return;
        if (_state != ButtonTriState.None)
        {
            _state = ButtonTriState.None;
            Update();
        }
        SelectedIndex = selectedIndex;
        ItemClicked?.Invoke(this, EventArgs.Empty);
    }

    protected override void DisposeCore(bool disposing)
    {
        base.DisposeCore(disposing);
        if (disposing)
        {
            DisposeHelper.SwapDisposeAtomic(ref _layout);
            DisposeHelper.DisposeAllUnsafe(in UnsafeHelper.GetArrayDataReference(_brushes), (nuint)Brush._Last);
        }
        SequenceHelper.Clear(_brushes);
    }
}
