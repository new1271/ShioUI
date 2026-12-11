using System.Runtime.InteropServices;

using ShioUI.Theme;

namespace ShioUI;

[StructLayout(LayoutKind.Auto)]
public readonly record struct RenderInformation(bool IgnoreNeedRefresh, ulong ThemeFramestamp,
    ulong LayoutFramestamp, ulong LastRenderFramestamp, ulong CurrentRenderFramestamp);

[StructLayout(LayoutKind.Auto)]
public readonly record struct RecalculateLayoutInformation(ulong Framestamp);

[StructLayout(LayoutKind.Auto)]
public readonly record struct ApplyThemeInformation(IThemeResourceProvider ResourceProvider, ulong Framestamp)
{
    public static ApplyThemeInformation CreateWithoutFramestamp(IThemeResourceProvider provider) => new(provider, 0);
}