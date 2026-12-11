namespace ShioUI;

public enum WindowMaterial : byte
{
    Default = byte.MaxValue,
    None = 0,
    Integrated,
    Gaussian,
    Acrylic,
    Mica,
    MicaAlt,
    _Last
}

// Incremental result enum
public enum RenderResult : uint
{
    Successed = 0,
    RenderDesync = 1,
    LayoutDesync = 2,
    ThemeDesync = 3
}