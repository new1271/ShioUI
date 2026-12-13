using System.Runtime.CompilerServices;

using RiceTea.Core;
using RiceTea.Core.Extensions;

using ShioUI.Traits;

namespace ShioUI.Controls;

public abstract partial class ButtonBase : UIElement, IMouseInteractHandler, IMouseTrackHandler
{
    private nuint _pressState, _enabled;
    private bool _isPressed;

    public ButtonBase(IElementContainer parent, string themePrefix) : base(parent, themePrefix)
    {
        _enabled = Booleans.TrueIntUnsigned;
        _pressState = (uint)ButtonTriState.None;
    }

    protected override void OnSizeChanged() => Update();

    void IMouseTrackHandler.OnMouseMove(in MouseEventArgs args)
    {
        uint pressState = Enabled ? (_isPressed ? (uint)ButtonTriState.Pressed : (uint)ButtonTriState.Hovered) : (uint)ButtonTriState.None;
        if (Atomics.Exchange(ref _pressState, pressState) != pressState)
            Update();
    }

    void IMouseTrackHandler.OnMouseLeave(in MouseEventArgs args)
    {
        const uint PressState = (uint)ButtonTriState.None;

        if (Atomics.Exchange(ref _pressState, PressState) != PressState)
            Update();
    }

    void IMouseInteractHandler.OnMouseDown(ref HandleableMouseEventArgs args)
    {
        if (!Enabled || !args.Buttons.HasFlagFast(MouseButtons.LeftButton))
            return;

        args.Handle();
        _isPressed = true;
        if (Atomics.Exchange(ref _pressState, (uint)ButtonTriState.Pressed) != (uint)ButtonTriState.Pressed)
            Update();
    }

    void IMouseInteractHandler.OnMouseUp(in MouseEventArgs args)
    {
        if (!Enabled || !args.Buttons.HasFlagFast(MouseButtons.LeftButton))
            return;

        _isPressed = false;
        if (PressState != ButtonTriState.Pressed)
            return;

        if (Atomics.Exchange(ref _pressState, (uint)ButtonTriState.Hovered) != (uint)ButtonTriState.Hovered)
            Update();
        OnClick(in args);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void OnClick(in MouseEventArgs args) => Click?.Invoke(this, args);
}
