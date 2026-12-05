using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ShioUI.Utils;

[StructLayout(LayoutKind.Auto)]
public readonly struct RecalculateLayoutInformation
{
    public readonly ulong LayoutFramestamp;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RecalculateLayoutInformation(ulong layoutFramestamp)
    {
        LayoutFramestamp = layoutFramestamp;
    }
}
