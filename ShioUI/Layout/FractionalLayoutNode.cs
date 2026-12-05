using System.Runtime.CompilerServices;

using ShioUI.Layout.Internals;

namespace ShioUI.Layout;

public abstract partial class FractionalLayoutNode : LayoutNodeBase<float>
{
    public static readonly FractionalLayoutNode Empty = new FixedValueLayoutNode.Fractional(0);

    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ReferenceEquals(this, Empty);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Compute(in LayoutContext context)
        => context.GetComputedValue(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FractionalLayoutNode Max(FractionalLayoutNode variable) => Max(this, variable);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FractionalLayoutNode Min(FractionalLayoutNode variable) => Min(this, variable);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public LayoutNode ToLayoutNode() => new Internals.TruncateLayoutNode(this);
}
