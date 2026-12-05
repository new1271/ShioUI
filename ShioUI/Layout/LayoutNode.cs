using System.Runtime.CompilerServices;

using ShioUI.Layout.Internals;

namespace ShioUI.Layout;

public abstract partial class LayoutNode : LayoutNodeBase<int>
{
    public static readonly LayoutNode Empty = new FixedValueLayoutNode(0);

    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ReferenceEquals(this, Empty);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Compute(in LayoutContext context)
        => context.GetComputedValue(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public LayoutNode Max(LayoutNode node) => Max(this, node);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public LayoutNode Min(LayoutNode node) => Min(this, node);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FractionalLayoutNode ToFractionalLayoutNode() => FractionalLayoutNode.FromLayoutNode(this);
}
