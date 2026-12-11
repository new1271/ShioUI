using System.Runtime.InteropServices;

namespace ShioUI.Utils;

[StructLayout(LayoutKind.Auto)]
public struct HitTestData
{
    public UIElement? LastHitElement;
}

[StructLayout(LayoutKind.Auto)]
public struct MouseMoveData
{
    public SystemCursorType? CursorType;
    public UIElement? LastHitElement;

    public readonly void Deconstruct(out SystemCursorType? cursorType, out UIElement? lastHitElement)
    {
        cursorType = CursorType;
        lastHitElement = LastHitElement;
    }
}
