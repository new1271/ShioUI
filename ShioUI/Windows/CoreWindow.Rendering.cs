using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

using InlineMethod;

using Microsoft.Win32;

using RiceTea.Core;
using RiceTea.Core.Buffers;
using RiceTea.Core.Collections;
using RiceTea.Core.Extensions;
using RiceTea.Core.Helpers;
using RiceTea.Core.Native;
using RiceTea.Core.Structures;
using RiceTea.Core.Threading;

using ShioUI.Caching;
using ShioUI.Extensions;
using ShioUI.Graphics;
using ShioUI.Graphics.Extensions;
using ShioUI.Graphics.Helpers;
using ShioUI.Graphics.Hosts;
using ShioUI.Graphics.Native.Direct2D;
using ShioUI.Graphics.Native.Direct2D.Brushes;
using ShioUI.Graphics.Native.DirectWrite;
using ShioUI.Graphics.Native.DXGI;
using ShioUI.Internals;
using ShioUI.Internals.Native;
using ShioUI.Layout;
using ShioUI.Layout.Internals;
using ShioUI.Theme;
using ShioUI.Traits;
using ShioUI.Utils;

namespace ShioUI.Windows;

partial class CoreWindow : IRenderable, IRenderWindow
{
    #region Enums
    [Flags]
    private enum UpdateFlags : long
    {
        None = 0,
        ChangeTitle = 0b1,
    }

    protected enum Brush : uint
    {
        TitleBackBrush,
        TitleForeBrush,
        TitleForeDeactiveBrush,
        TitleCloseButtonActiveBrush,
        _Last,
    }
    #endregion

    #region Static Fields    
    private static readonly string[] _brushNames = new string[(int)Brush._Last]
    {
        "back",
        "fore.active",
        "fore.deactive",
        "closeButton.active",
    }.WithPrefix("app.title.").ToLowerAscii();

    [ThreadStatic]
    private static ContentPageScopeParams _contentPageScopeParams;
    #endregion

    #region Fields
    private readonly GCHandle[] _recordedMouseDownHitElementRefs = new GCHandle[7]; // MouseButtons._Mask == 0x7F, The count of available bit fields always be 7;
    private readonly Lock _syncLock = new Lock(), _activeElementsCacheViewLock = new Lock(), _allElementsCacheViewLock = new Lock();
    private readonly WindowMaterial _windowMaterial;

    private LimitedImmutableArrayView<UIElement?>?
        _activeElementsCacheView = LimitedImmutableArrayView<UIElement?>.Empty,
        _allElementsCacheView = LimitedImmutableArrayView<UIElement?>.Empty;
    private SimpleGraphicsHost? _host;
    private DirtyAreaCollector? _collector;
    private RenderingController? _controller;
    private UIElement? _overlayElement;
    private IThemeResourceProvider? _resourceProvider;
    private WindowMaterial _actualWindowMaterial;
    private GCHandle _lastMouseMoveHitElementRef, _recordedLastMouseMoveHitElementRef, _focusElementRef;
    private ulong _activeElementsCacheFramestamp, _allElementsCacheFramestamp, _themeFramestamp;
    private long _updateFlags = Booleans.TrueLong;
    #endregion

    #region Rendering Fields
    private readonly D2D1Brush[] _brushes = new D2D1Brush[(int)Brush._Last];

    private GraphicsDeviceProvider? _graphicsDeviceProvider;
    private D2D1DeviceContext? _deviceContext;
    private DWriteTextLayout? _titleLayout;
    private D2D1ColorF _clearDCColor, _windowBaseColor;
    private StateTiny.SingleWriter<Rectangle> _minimizeButtonBounds, _maximizeButtonBounds, _closeButtonBounds, _pageBounds, _titleBarBounds;
    private ulong _resizeTimestamp, _renderFramestamp, _activeBorderSize, _normalBorderSize;
    private nuint _ownedGDP, _recreateGraphicsDeviceProviderBarrier, _recalculateLayoutVersion;

    protected BitVector64 _titleBarButtonStatus, _titleBarButtonChangedStatus;
    #endregion

    #region Static Properties
    public static LayoutNode PageWidthDefinition
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => PageWidthLayoutNode.Instance;
    }

    public static LayoutNode PageHeightDefinition
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => PageHeightLayoutNode.Instance;
    }
    #endregion

    #region Properties
    public WindowMaterial WindowMaterial
    {
        get => _windowMaterial;
        init => _windowMaterial = value;
    }

    public WindowMaterial ActualWindowMaterial => _actualWindowMaterial;

    protected ulong RenderTimestamp => Atomics.Read(ref _renderFramestamp);

    public D2D1ColorF ClearDCColor => _clearDCColor;

    public D2D1ColorF WindowBaseColor => _windowBaseColor;

    public Size ActiveBorderSize
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => BoundsHelper.AsSize(Atomics.Read(ref _activeBorderSize));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private set => Atomics.Write(ref _activeBorderSize, BoundsHelper.AsUInt64(value));
    }

    private Size NormalBorderSize
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => BoundsHelper.AsSize(Atomics.Read(ref _normalBorderSize));
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Atomics.Write(ref _normalBorderSize, BoundsHelper.AsUInt64(value));
    }

    public Rectangle MinimizeButtonBounds => _minimizeButtonBounds.Value;

    public Point MinimizeButtonLocation => BoundsHelper.FastGetLocation(in _minimizeButtonBounds);

    public Size MinimizeButtonSize => BoundsHelper.FastGetSize(in _minimizeButtonBounds);

    public Rectangle MaximizeButtonBounds => _maximizeButtonBounds.Value;

    public Point MaximizeButtonLocation => BoundsHelper.FastGetLocation(in _maximizeButtonBounds);

    public Size MaximizeButtonSize => BoundsHelper.FastGetSize(in _maximizeButtonBounds);

    public Rectangle CloseButtonBounds => _closeButtonBounds.Value;

    public Point CloseButtonLocation => BoundsHelper.FastGetLocation(in _closeButtonBounds);

    public Size CloseButtonSize => BoundsHelper.FastGetSize(in _closeButtonBounds);

    public Rectangle TitleBarBounds => _titleBarBounds.Value;

    public Point TitleBarLocation => BoundsHelper.FastGetLocation(in _titleBarBounds);

    public Size TitleBarSize => BoundsHelper.FastGetSize(in _titleBarBounds);

    public Rectangle PageBounds => _pageBounds.Value;

    public Point PageLocation => BoundsHelper.FastGetLocation(in _pageBounds);

    public Size PageSize => BoundsHelper.FastGetSize(in _pageBounds);
    #endregion

    #region Init
    private static GraphicsDeviceProvider CreateGraphicsDeviceProvider()
    {
        string targetGpuName = ShioSettings.TargetGpuName;
        bool isDebug = ShioSettings.UseDebugMode;
        if (StringHelper.IsNullOrEmpty(targetGpuName))
            return new GraphicsDeviceProvider(DXGIGpuPreference.Invalid, isDebug);
        if (targetGpuName.StartsWith('#'))
        {
            DXGIGpuPreference preference = targetGpuName switch
            {
                ShioSettings.ReservedGpuName_Default => DXGIGpuPreference.Unspecified,
                ShioSettings.ReservedGpuName_MinimumPower => DXGIGpuPreference.MinimumPower,
                ShioSettings.ReservedGpuName_HighPerformance => DXGIGpuPreference.HighPerformance,
                _ => DXGIGpuPreference.Invalid,
            };
            return new GraphicsDeviceProvider(preference, isDebug);
        }
        return new GraphicsDeviceProvider(targetGpuName, isDebug);
    }

    [Inline(InlineBehavior.Remove)]
    private void InitRenderObjects(IntPtr handle)
    {
        if (!InitRenderObjectsCore(handle, GetGraphicsDeviceProvider(), out D2D1DeviceContext? deviceContext))
            return;
        _deviceContext = deviceContext;

        CoreWindow? parent = _parent;
        InitializeElements();
        if (parent is null)
            ApplyTheme(ThemeResourceProvider.CreateResourceProviderUnsafe(deviceContext, ThemeManager.CurrentTheme, _actualWindowMaterial));
        else
            ApplyTheme(parent._resourceProvider!.Clone());
        SystemEvents.DisplaySettingsChanging += SystemEvents_DisplaySettingsChanging;
        SystemEvents.DisplaySettingsChanged += SystemEvents_DisplaySettingsChanged;
        SystemEvents.PowerModeChanged += SystemEvents_PowerModeChanged;
        SystemEvents.SessionSwitch += SystemEvents_SessionSwitch;
    }

    private bool InitRenderObjectsCore(IntPtr handle, GraphicsDeviceProvider provider, [NotNullWhen(true)] out D2D1DeviceContext? deviceContext)
    {
        if (handle == IntPtr.Zero)
        {
            deviceContext = null;
            return false;
        }

        CoreWindow? parent = _parent;

        SimpleGraphicsHost host;
        SystemVersionLevel versionLevel = SystemConstants.VersionLevel;
        bool useFlipModel = ExtendedStyles.HasFlagFast(WindowExtendedStyles.NoRedirectionBitmap);
        bool useDComp = useFlipModel && provider.IsSupportDComp && provider.IsSupportSwapChain1;
        host = GraphicsHostHelper.CreateSwapChainGraphicsHost(handle, provider, useFlipModel, useDComp, _windowMaterial == WindowMaterial.None);
        Atomics.Write(ref _host, host);
        Atomics.Write(ref _collector, new DirtyAreaCollector(host));
        if (parent is null)
            host.DeviceRemoved += GraphicsHost_DeviceRemoved;
        deviceContext = host.GetDeviceContext();
        if (deviceContext is null)
            return false;
        (uint dpiX, uint dpiY) = Dpi;
        if (dpiX != SystemConstants.DefaultDpiX || dpiY != SystemConstants.DefaultDpiY)
            deviceContext.Dpi = new PointF(dpiX, dpiY);
        return true;
    }

    private void GraphicsHost_DeviceRemoved(object? sender, EventArgs e)
    {
        if (sender is not SimpleGraphicsHost host || !ReferenceEquals(host, Atomics.Read(ref _host)))
            return;
        WindowMessageLoop.InvokeAsync(static window => window.OnDeviveRemoved(), this);
    }

    private void OnDeviveRemoved()
    {
        if (Atomics.Exchange(ref _recreateGraphicsDeviceProviderBarrier, UnsafeHelper.GetMaxValue<nuint>()) != 0)
            return;

        GraphicsDeviceProvider? collectionTarget = Atomics.Read(ref _graphicsDeviceProvider);
        if (collectionTarget is not null)
        {
            StopAllRenderingFromGDREvent();
            GC.Collect(GC.GetGeneration(collectionTarget), GCCollectionMode.Forced, blocking: true, compacting: true);
            GC.WaitForPendingFinalizers();
            RecreateResourcesFromGDREvent(null, null);
        }
        else
        {
            StopAllRenderingFromGDREvent();
            RecreateResourcesFromGDREvent(null, null);
        }

        Atomics.Exchange(ref _recreateGraphicsDeviceProviderBarrier, 0);
    }

    private unsafe void StopAllRenderingFromGDREvent()
    {
        DebugHelper.WriteLine("GDR event triggered. Stopping all rendering...");

        RenderingController? controller = GetRenderingController();
        if (controller is null)
            return;
        controller.Lock();
        controller.WaitForRendering();
        Lock syncLock = _syncLock;
        syncLock.Enter();
        try
        {
            DisposeHelper.SwapDisposeAtomicWeak(ref _resourceProvider, ThemeResourceProvider.Empty);
            ApplyThemeCore(ThemeResourceProvider.Empty);
            DisposeHelper.SwapDisposeAtomic(ref _host);
            Atomics.Exchange(ref _collector, null);
            Atomics.Exchange(ref _deviceContext, null);
            if (TryGetWindowListSnapshot(_childrenReferenceList, out NativeMemoryPool? pool,
                out TypedNativeMemoryBlock<GCHandle> handles, out int count))
            {
                try
                {
                    DebugHelper.ThrowIf(count <= 0);
                    GCHandle* ptr = handles.NativePointer;
                    for (int i = 0; i < count; i++)
                    {
                        GCHandle handle = ptr[i];
                        if (!handle.IsAllocated || handle.Target is not CoreWindow window || window.IsDisposed)
                            continue;
                        window.StopAllRenderingFromGDREvent();
                    }
                }
                finally
                {
                    pool.Return(handles);
                }
            }
        }
        catch (Exception)
        {
            syncLock.Exit();
        }
    }

    private unsafe void RecreateResourcesFromGDREvent(GraphicsDeviceProvider? deviceProvider, IThemeResourceProvider? resourceProvider)
    {
        try
        {
            if (deviceProvider is null)
            {
                DebugHelper.WriteLine("Recreating GDP...");
                deviceProvider = CreateGraphicsDeviceProvider();
                Atomics.Write(ref _ownedGDP, UnsafeHelper.GetMaxValue<nuint>());
                DebugHelper.WriteLine("Recreated GDP...");
            }
            else
            {
                Atomics.Write(ref _ownedGDP, 0);
            }
            DisposeHelper.SwapDisposeAtomic(ref _graphicsDeviceProvider, deviceProvider);

            DebugHelper.WriteLine("Recreating device context...");
            if (!InitRenderObjectsCore(Handle, deviceProvider, out D2D1DeviceContext? deviceContext))
            {
                DebugHelper.WriteLine("Failed to recreate device context in GDR event.");
                return;
            }
            RenderingController? controller = GetRenderingController();
            DebugHelper.ThrowIf(controller is null);
            _deviceContext = deviceContext;

            DebugHelper.WriteLine("Recreating resources...");
            resourceProvider ??= ThemeResourceProvider.CreateResourceProvider(this, ThemeManager.CurrentTheme);
            DisposeHelper.SwapDisposeAtomicWeak(ref _resourceProvider, resourceProvider);
            ApplyThemeCore(resourceProvider);
            if (TryGetWindowListSnapshot(_childrenReferenceList, out NativeMemoryPool? pool,
                out TypedNativeMemoryBlock<GCHandle> handles, out int count))
            {
                try
                {
                    DebugHelper.ThrowIf(count <= 0);
                    GCHandle* ptr = handles.NativePointer;
                    for (int i = 0; i < count; i++)
                    {
                        GCHandle handle = ptr[i];
                        if (!handle.IsAllocated || handle.Target is not CoreWindow window || window.IsDisposed)
                            continue;
                        window.RecreateResourcesFromGDREvent(deviceProvider, resourceProvider);
                    }
                }
                finally
                {
                    pool.Return(handles);
                }
            }
            InvalidateLayoutCoreUnchecked(controller, ref _sizeModeState);
            controller.Unlock();
        }
        finally
        {
            _syncLock.Exit();
        }
    }
    #endregion

    #region Override Methods
    private void OnFirstTimeShow_Delayed()
    {
        PointF point = ScreenToWindow(MouseHelper.GetMousePosition());
        OnMouseMove(new HandleableMouseEventArgs(point));
    }

    protected override void OnClosing(ref ClosingEventArgs args)
    {
        base.OnClosing(ref args);

        if (args.Cancelled)
            return;

        SystemEvents.DisplaySettingsChanging -= SystemEvents_DisplaySettingsChanging;
        SystemEvents.DisplaySettingsChanged -= SystemEvents_DisplaySettingsChanged;
        SystemEvents.PowerModeChanged -= SystemEvents_PowerModeChanged;
        SystemEvents.SessionSwitch -= SystemEvents_SessionSwitch;
    }
    #endregion

    #region Implements Methods
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public GraphicsDeviceProvider GetGraphicsDeviceProvider()
    {
        if (Atomics.Read(ref _recreateGraphicsDeviceProviderBarrier) != 0)
            SpinWait.SpinUntil(() => Atomics.Read(ref _recreateGraphicsDeviceProviderBarrier) == 0);
        GraphicsDeviceProvider? deviceProvider = Atomics.Read(ref _graphicsDeviceProvider);
        if (deviceProvider is not null)
            goto Return;
        deviceProvider = CreateGraphicsDeviceProvider();
        GraphicsDeviceProvider? oldDeviceProvider = Atomics.CompareExchange(ref _graphicsDeviceProvider, deviceProvider, null);
        if (oldDeviceProvider is null)
        {
            Atomics.Write(ref _ownedGDP, UnsafeHelper.GetMaxValue<nuint>());
            goto Return;
        }
        deviceProvider.Dispose();
        return oldDeviceProvider;

    Return:
        return deviceProvider;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetGraphicsDeviceProvider([NotNullWhen(true)] out GraphicsDeviceProvider? deviceProvider)
    {
        deviceProvider = Atomics.Read(ref _graphicsDeviceProvider);
        if (deviceProvider is null)
            return false;
        if (Atomics.Read(ref _recreateGraphicsDeviceProviderBarrier) != 0)
            SpinWait.SpinUntil(() => Atomics.Read(ref _recreateGraphicsDeviceProviderBarrier) == 0);
        deviceProvider = Atomics.Read(ref _graphicsDeviceProvider);
        return deviceProvider is not null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DXGISwapChain GetSwapChain() => Atomics.Read(ref _host)!.GetSwapChain();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public D2D1DeviceContext GetDeviceContext() => NullSafetyHelper.ThrowIfNull(_deviceContext);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RenderingController? GetRenderingController() => Atomics.Read(ref _controller);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public LimitedImmutableArrayView<UIElement?> GetActiveElements()
    {
        lock (_activeElementsCacheViewLock)
        {
            LimitedImmutableArrayView<UIElement?>? result;
            if (_activeElementsCacheFramestamp == Atomics.Read(ref _renderFramestamp))
            {
                result = _activeElementsCacheView;
                if (result is not null)
                    return result;
            }
            using (CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope())
            {
                result = new LimitedImmutableArrayView<UIElement?>(scope.ToArray(), scope.Count);
                _activeElementsCacheFramestamp = scope.Version;
            }
            _activeElementsCacheView = result;
            return result;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public LimitedImmutableArrayView<UIElement?> GetAllElements()
    {
        lock (_allElementsCacheViewLock)
        {
            LimitedImmutableArrayView<UIElement?>? result;
            if (_allElementsCacheFramestamp == Atomics.Read(ref _renderFramestamp))
            {
                result = _allElementsCacheView;
                if (result is not null)
                    return result;
            }
            using (CacheStore<UIElement?>.Scope scope = EnterAllElementsCacheScope())
            {
                result = new LimitedImmutableArrayView<UIElement?>(scope.ToArray(), scope.Count);
                _allElementsCacheFramestamp = scope.Version;
            }
            _allElementsCacheView = result;
            return result;
        }
    }

    public virtual void RenderBackground(UIElement element, in RegionalRenderingContext context)
        => RenderPageBackground(context);

    void IRenderable.Render(RenderingController controller)
    {
        RenderingFlags flags = controller.GetAndResetRenderingFlags();
        if (!flags.HasRenderRequest())
            return;
        if (!RenderCore(controller, flags))
            controller.RequestUpdateUnsafe(flags);
    }

    public IThemeResourceProvider? GetThemeResourceProvider() => Atomics.Read(ref _resourceProvider);

    public ContentPageScope EnterContentPageScope()
    {
        ref ContentPageScopeParams @params = ref _contentPageScopeParams;
        if (@params.PageLeftDefinition is null)
        {
            LayoutNode emptyNode = LayoutNode.Empty;
            LayoutNode widthNode = PageWidthLayoutNode.Instance;
            LayoutNode heightNode = PageHeightLayoutNode.Instance;
            @params = new ContentPageScopeParams(emptyNode, emptyNode, widthNode, heightNode, widthNode, heightNode);
        }
        return ContentPageScope.Create(this, @params);
    }

    IEnumerable<UIElement?> IElementContainer.GetActiveElements() => GetActiveElements();

    IEnumerable<UIElement?> IElementContainer.GetAllElements() => GetAllElements();

    bool IElementContainer.IsBackgroundOpaque(UIElement element) => IsBackgroundOpaque(element);

    IElementContainer IElementContainer.Parent => this;

    IRenderWindow IElementContainer.Window => this;

    CoreWindow IElementContainer.RootWindow => this;

    IThemeResourceProvider? IRenderWindow.GetDefaultThemeResourceProvider() => GetThemeResourceProvider();

    IThemeResourceProvider IRenderWindow.CreateThemeResourceProvider(IThemeContext context)
        => ThemeResourceProvider.CreateResourceProvider(this, context);

    Vector2 IRenderWindow.GetDpiScaleFactor() => _dpiScaleFactor;

    Vector2 IRenderWindow.GetDpiScaleFactorInversed() => _dpiScaleFactorInversed;

    Point IRenderWindow.InnerPageToPage(Point point) => PageToWindow(point);

    PointF IRenderWindow.InnerPageToPage(PointF point) => PageToWindow(point);

    Point IRenderWindow.PageToInnerPage(Point point) => WindowToPage(point);

    PointF IRenderWindow.PageToInnerPage(PointF point) => WindowToPage(point);

    RenderResult IRenderWindow.RenderPage(in RegionalRenderingContext context, in RenderInformation information)
        => NotSupportedException.Throw<RenderResult>();

    protected virtual bool IsBackgroundOpaque(UIElement element) => IsBackgroundOpaque();

    protected virtual bool IsBackgroundOpaque() => _windowBaseColor.A >= 1.0f;
    #endregion

    #region Abstract Methods
    protected abstract void InitializeElements();

    protected abstract IEnumerable<UIElement?> EnumerateActiveElements();
    #endregion

    #region Virtual Methods
    protected virtual IEnumerable<UIElement?> EnumerateAllElements() => EnumerateActiveElements();

    protected virtual void ApplyThemeCore(IThemeResourceProvider provider)
    {
        _clearDCColor = provider.TryGetColor(ThemeConstants.ClearDCColorNode, out D2D1ColorF color) ? color : default;
        _windowBaseColor = provider.TryGetColor(ThemeConstants.WindowBaseColorNode, out color) ? color : default;
        UIElementHelper.ApplyThemeBrushesUnsafe(provider, _brushes, _brushNames, (nuint)Brush._Last);
        MaterialHelper.ResetBlur(this);

        ulong framestamp = GlobalFramestamp.Generate();
        Atomics.Write(ref _themeFramestamp, framestamp);
        ApplyThemeInformation information = new ApplyThemeInformation(provider, framestamp);
        ApplyThemeToAllElements(information);
        ApplyThemeToOverlayElement(information);
    }

    protected virtual void ApplyThemeToAllElements(in ApplyThemeInformation information)
    {
        using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
        UIElementHelper.ApplyThemeToElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, information);
    }

    protected virtual void ApplyThemeToActiveElementsIfNeeded(in ApplyThemeInformation information)
    {
        using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
        UIElementHelper.ApplyThemeToElementsIfNeededUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, information);
    }

    private void ApplyThemeToOverlayElement(in ApplyThemeInformation information) 
        => UIElementHelper.ApplyThemeToElement(GetOverlayElement(), information);

    private void ApplyThemeToOverlayElementIfNeeded(in ApplyThemeInformation information)
        => UIElementHelper.ApplyThemeToElementIfNeeded(GetOverlayElement(), information);

    public virtual Point PageToWindow(Point point) => GraphicsUtils.PointToPage(PageLocation, point);

    public virtual PointF PageToWindow(PointF point) => GraphicsUtils.PointToPage(PageLocation, point);

    public virtual Point WindowToPage(Point point) => GraphicsUtils.PointToLocal(PageLocation, point);

    public virtual PointF WindowToPage(PointF point) => GraphicsUtils.PointToLocal(PageLocation, point);

    protected Point LogicalToPhysical(Point point) => GraphicsUtils.ScalingPoint(point, _dpiScaleFactor);

    protected Point LogicalToPhysical(PointF point) => GraphicsUtils.ScalingPointAndConvert(point, _dpiScaleFactor);

    protected PointF PhysicalToLogical(Point point) => GraphicsUtils.ScalingPointAndConvert(point, _dpiScaleFactorInversed);

    protected virtual void OnMouseDownForElements(ref HandleableMouseEventArgs args, ref HitTestData data)
    {
        UIElement? overlayElement = GetOverlayElement();
        if (args.Handled)
        {
            ref readonly MouseEventArgs readonlyArgs = ref UnsafeHelper.As<HandleableMouseEventArgs, MouseEventArgs>(ref args);
            if (overlayElement is not null)
                UIElementHelper.OnGlobalMouseDownForElement(overlayElement, in readonlyArgs);
            else
            {
                using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
                UIElementHelper.OnGlobalMouseDownForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, in readonlyArgs);
            }
        }
        else
        {
            if (overlayElement is not null)
                UIElementHelper.OnMouseDownForElement(overlayElement, ref args, ref data);
            else
            {
                using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
                UIElementHelper.OnMouseDownForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args, ref data);
            }
        }
    }

    protected virtual void OnMouseMoveForElements(in MouseEventArgs args, ref MouseMoveData data)
    {
        UIElement? overlayElement = GetOverlayElement();
        if (overlayElement is not null)
            UIElementHelper.OnMouseMoveForElement(overlayElement, args, ref data);
        else
        {
            using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
            UIElementHelper.OnMouseMoveForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, args, ref data);
        }
    }

    protected virtual void OnMouseUpForElements(in MouseEventArgs args)
    {
        UIElement? overlayElement = GetOverlayElement();
        if (overlayElement is not null)
            UIElementHelper.OnGlobalMouseUpForElement(overlayElement, in args);
        else
        {
            using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
            UIElementHelper.OnGlobalMouseUpForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, in args);
        }
    }

    protected virtual void OnMouseScrollForElements(ref HandleableMouseEventArgs args, ref HitTestData data)
    {
        UIElement? overlayElement = GetOverlayElement();
        if (args.Handled)
        {
            ref readonly MouseEventArgs readonlyArgs = ref UnsafeHelper.As<HandleableMouseEventArgs, MouseEventArgs>(ref args);
            if (overlayElement is not null)
                UIElementHelper.OnGlobalMouseScrollForElement(overlayElement, in readonlyArgs);
            else
            {
                using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
                UIElementHelper.OnGlobalMouseScrollForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, in readonlyArgs);
            }
        }
        else
        {
            if (overlayElement is not null)
                UIElementHelper.OnMouseScrollForElement(overlayElement, ref args, ref data);
            else
            {
                using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
                UIElementHelper.OnMouseScrollForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args, ref data);
            }
        }
    }

    protected virtual void OnKeyDownForElements(ref KeyEventArgs args)
    {
        if (args.Handled)
            return;
        UIElement? overlayElement = GetOverlayElement();
        if (overlayElement is not null)
            UIElementHelper.OnKeyDownForElement(overlayElement, ref args);
        else
        {
            using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
            UIElementHelper.OnKeyDownForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args);
        }
    }

    protected virtual void OnKeyUpForElements(ref KeyEventArgs args)
    {
        if (args.Handled)
            return;
        UIElement? overlayElement = GetOverlayElement();
        if (overlayElement is not null)
            UIElementHelper.OnKeyUpForElement(overlayElement, ref args);
        else
        {
            using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
            UIElementHelper.OnKeyUpForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args);
        }
    }

    protected virtual void OnCharacterInputForElements(ref CharacterEventArgs args)
    {
        if (args.Handled)
            return;
        UIElement? overlayElement = GetOverlayElement();
        if (overlayElement is not null)
            UIElementHelper.OnCharacterInputForElement(overlayElement, ref args);
        else
        {
            using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
            UIElementHelper.OnCharacterInputForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, ref args);
        }
    }

    protected virtual void OnDpiChangedForElements(in DpiChangedEventArgs args)
    {
        UIElementHelper.OnDpiChangedForElement(GetOverlayElement(), in args);

        using CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope();
        UIElementHelper.OnDpiChangedForElementsUnsafe(in scope.GetReferenceOfFirstElement(), scope.Count, in args);
    }

    protected unsafe virtual void RecalculateLayout(ref WindowLayoutData data, Size windowSize)
    {
        Rectangle pageBounds;
        Size pageSize;
        if (_isIntegratedMaterial)
        {
            pageSize = ClientSize;
            pageBounds = new Rectangle(Point.Empty, pageSize);
        }
        else
        {
            IntPtr handle = Handle;
            if (handle == IntPtr.Zero)
                return;

            Vector2 dpiScaleFactorInversed = _dpiScaleFactorInversed;
            Size activeBorderSize;
            if (User32.IsZoomed(handle))
            {
                activeBorderSize = Size.Empty;
            }
            else
            {
                activeBorderSize = NormalBorderSize;
            }
            data.ActiveBorderSize = activeBorderSize;
            int x = windowSize.Width - 1;
            data.CloseButtonBounds = new Rectangle(x -= UIConstantsPrivate.TitleBarButtonSizeWidth, 0,
                UIConstantsPrivate.TitleBarButtonSizeWidth, UIConstantsPrivate.TitleBarHeight);
            data.MaximizeButtonBounds = new Rectangle(x -= UIConstantsPrivate.TitleBarButtonSizeWidth, 0,
                UIConstantsPrivate.TitleBarButtonSizeWidth, UIConstantsPrivate.TitleBarHeight);
            data.MinimizeButtonBounds = new Rectangle(x -= UIConstantsPrivate.TitleBarButtonSizeWidth, 0,
                UIConstantsPrivate.TitleBarButtonSizeWidth, UIConstantsPrivate.TitleBarHeight);
            Rectangle titleBarBounds = new Rectangle(0, 0, x, UIConstantsPrivate.TitleBarHeight);
            pageBounds = Rectangle.FromLTRB(
                left: activeBorderSize.Width,
                top: titleBarBounds.Bottom + 1,
                right: windowSize.Width - activeBorderSize.Width,
                bottom: windowSize.Height - activeBorderSize.Height);
            pageSize = pageBounds.Size;
            data.TitleBarBounds = titleBarBounds;
        }

        data.PageBounds = pageBounds;
    }

    protected virtual void RecalculatePageLayout(Size pageSize, in RecalculateLayoutInformation information)
    {
        using LayoutEngineRentScope engine = LayoutEngine.Rent();
        using (CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope())
            engine.RecalculateLayoutUnsafe(pageSize, in scope.GetReferenceOfFirstElement(), scope.Count, information);
        engine.RecalculateLayout(pageSize, GetOverlayElement(), information);
        Thread.MemoryBarrier();
    }
    #endregion

    #region Rendering
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected UIElement? GetFocusedElement()
    {
        lock (_syncLock)
        {
            GCHandle elementRef = _focusElementRef;
            if (elementRef.IsAllocated && elementRef.Target is UIElement element)
                return element;
            return null;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected UIElement? GetOverlayElement()
    {
        lock (_syncLock)
            return _overlayElement;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected D2D1Brush GetBrush(Brush brush)
    {
        if (brush >= Brush._Last)
            ArgumentOutOfRangeException.Throw(nameof(brush));
        return UnsafeHelper.AddTypedOffset(ref UnsafeHelper.GetArrayDataReference(_brushes), (nuint)brush);
    }

    [Inline]
    private bool RenderCore(RenderingController controller, RenderingFlags flags)
    {
        SimpleGraphicsHost? host = Atomics.Read(ref _host);
        if (host is null || host.IsDisposed)
            return false;
        DirtyAreaCollector? collector = Atomics.Read(ref _collector);
        if (collector is null)
            return false;

        ulong renderFramestamp = GlobalFramestamp.Generate();
        WindowRenderingData data = new()
        {
            Layout = new()
            {
                MinimizeButtonBounds = _minimizeButtonBounds.GetValueUnsafe(),
                MaximizeButtonBounds = _maximizeButtonBounds.GetValueUnsafe(),
                CloseButtonBounds = _closeButtonBounds.GetValueUnsafe(),
                PageBounds = _pageBounds.GetValueUnsafe(),
                TitleBarBounds = _titleBarBounds.GetValueUnsafe(),
                ActiveBorderSize = BoundsHelper.AsSize(_activeBorderSize)
            },
            ThemeFramestamp = Atomics.Read(ref _themeFramestamp),
            LayoutFramestamp = _resizeTimestamp,
            LastRenderTimestamp = _renderFramestamp,
            CurrentRenderTimestamp = renderFramestamp
        };
        Atomics.Write(ref _renderFramestamp, renderFramestamp);
        _activeElementsCacheStore.Update(renderFramestamp);
        _allElementsCacheStore.Update(renderFramestamp);

        bool renderAll = flags.HasRedrawAll();
        if (flags.HasResize())
        {
            if (!TryResize(host, controller, ref data, flags, ref renderAll))
                return false;
            if (host is OptimizedGraphicsHost optimizedHost)
                renderAll |= optimizedHost.ForcePresentAll;
        }
        D2D1DeviceContext? deviceContext = host.BeginDraw();
        if (deviceContext is null || deviceContext.IsDisposed)
            return true;

        bool presented;
        RenderResult renderResult;
        ClearTypeSwitcher.SetClearType(deviceContext, false);
        if (renderAll)
            (presented, renderResult) = Render_All(host, deviceContext, in data);
        else
            (presented, renderResult) = Render_Incremental(host, deviceContext, collector, in data);

        if (renderResult.IsSuccessed())
            return presented;
        else
            return Overdraw(host, controller, renderResult, ref data);

        [MethodImpl(MethodImplOptions.NoInlining)]
        bool TryResize(SimpleGraphicsHost host, RenderingController controller, ref WindowRenderingData data, RenderingFlags flags, ref bool renderAll)
        {
            bool resizeTemporarily = flags.HasResizeTemporarily();
            Size clirentSizeInPixel = RawClientSize;
            if (clirentSizeInPixel.Width <= 0 || clirentSizeInPixel.Height <= 0)
                return false;
            if (resizeTemporarily)
                renderAll |= host.ResizeTemporarily(clirentSizeInPixel);
            else
                renderAll |= host.Resize(clirentSizeInPixel);
            Thread.MemoryBarrier();
            if (renderAll)
            {
                data.LayoutFramestamp = GlobalFramestamp.Generate();

                ref WindowLayoutData layoutData = ref data.Layout;
                RecalculateLayout(
                    data: ref layoutData,
                    windowSize: GraphicsUtils.ScalingSizeAndConvert(clirentSizeInPixel, _dpiScaleFactorInversed));
                _minimizeButtonBounds.Value = layoutData.MinimizeButtonBounds;
                _maximizeButtonBounds.Value = layoutData.MaximizeButtonBounds;
                _closeButtonBounds.Value = layoutData.CloseButtonBounds;
                _pageBounds.Value = layoutData.PageBounds;
                _titleBarBounds.Value = layoutData.TitleBarBounds;

                ulong timestamp = data.LayoutFramestamp;
                _resizeTimestamp = timestamp;
                ActiveBorderSize = layoutData.ActiveBorderSize;
                Atomics.Increment(ref _recalculateLayoutVersion);

                Size pageSize = layoutData.PageSize;
                if (pageSize.IsValid())
                    RecalculatePageLayout(pageSize, new(data.LayoutFramestamp));
            }
            flags = controller.GetAndResetRenderingFlags();
            renderAll |= flags.HasRedrawAll();
            if (resizeTemporarily || flags.HasResize())
                controller.RequestUpdateAndResize(flags.HasResizeTemporarily(), redrawAll: false);
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        (bool Presented, RenderResult RenderResult) Render_All(SimpleGraphicsHost host, D2D1DeviceContext deviceContext, in WindowRenderingData data)
        {
            RenderResult result = RenderResult.Successed;
            try
            {
                DirtyAreaCollector collector = DirtyAreaCollector.Empty;
                RenderTitle(deviceContext, collector, force: true, in data);
                Rectangle pageBounds = data.Layout.PageBounds;
                if (pageBounds.IsValid())
                {
                    using RegionalRenderingContext context = RegionalRenderingContext.Create(deviceContext, collector, _dpiScaleFactor,
                        pageBounds, D2D1AntialiasMode.Aliased, IsBackgroundOpaque(), out _);
                    result = RenderPage(context, in data);
                }
            }
            finally
            {
                host.Flush();
            }

            return (Presented: result.IsSuccessed() && host.TryPresent(), RenderResult: result);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        (bool Presented, RenderResult RenderResult) Render_Incremental(SimpleGraphicsHost host, D2D1DeviceContext deviceContext, DirtyAreaCollector collector, in WindowRenderingData data)
        {
            Vector2 dpiScaleFactor = _dpiScaleFactor;
            RenderResult result = RenderResult.Successed;
            try
            {
                RenderTitle(deviceContext, collector, force: false, in data);
                Rectangle pageBounds = data.Layout.PageBounds;
                if (pageBounds.IsValid())
                {
                    using RegionalRenderingContext context = RegionalRenderingContext.Create(deviceContext, collector, dpiScaleFactor,
                        pageBounds, D2D1AntialiasMode.Aliased, IsBackgroundOpaque(), out _);
                    result = RenderPage(context, in data);
                }
            }
            finally
            {
                host.Flush();
            }

            if (result.IsSuccessed())
                return (Presented: collector.TryPresent(dpiScaleFactor), RenderResult: RenderResult.Successed);

            collector.Clear();
            return (Presented: false, RenderResult: result);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        bool Overdraw(SimpleGraphicsHost host, RenderingController controller, RenderResult renderResult, ref WindowRenderingData data)
        {
            Size pageSize = data.Layout.PageSize;
            if (!pageSize.IsValid())
                return false;

            (bool Presented, RenderResult RenderResult) result;
            bool debugMode = ShioSettings.UseDebugMode && Debugger.IsAttached;
            nuint renderDesyncTimes = 0, layoutDesyncTimes = 0, retryTimes = 0;
            do
            {
                if (renderResult >= RenderResult.LayoutDesync)
                {
                    if (debugMode)
                    {
                        renderDesyncTimes = 0;
                        if (++layoutDesyncTimes > 3)
                        {
                            layoutDesyncTimes = 3;
                            Debugger.Log(level: 1, "UI Rendering warning",
                                $"Thread {NativeMethods.GetCurrentThreadId()}(Name = {Thread.CurrentThread.Name}) is re-rendering in LayoutDesync state for this frame over 3 times! (Timestamp = ${data.CurrentRenderTimestamp})\n");
                        }
                    }

                    if (renderResult >= RenderResult.ThemeDesync && _resourceProvider is IThemeResourceProvider resourceProvider)
                    {
                        ApplyThemeInformation information = new ApplyThemeInformation(resourceProvider, data.ThemeFramestamp);
                        ApplyThemeToActiveElementsIfNeeded(information);
                        ApplyThemeToOverlayElementIfNeeded(information);
                    }

                    RenderingFlags flags = controller.GetAndResetRenderingFlags(); // 反正都要二次重繪，那就在拉取一次最新的渲染旗標並重置，以減少過度渲染的機會
                    if (flags.HasResize())
                    {
                        bool dropped = true;
                        if (!TryResize(host, controller, ref data, flags, ref dropped) || !(pageSize = data.Layout.PageSize).IsValid())
                            return false;
                    }
                    else
                    {
                        ulong framestamp = GlobalFramestamp.Generate();
                        data.LayoutFramestamp = framestamp;
                        RecalculatePageLayout(pageSize, new(framestamp));
                    }
                }
                else
                {
                    DebugHelper.ThrowIf(renderResult != RenderResult.RenderDesync);
                    if (debugMode)
                    {
                        layoutDesyncTimes = 0;
                        if (++renderDesyncTimes > 3)
                        {
                            renderDesyncTimes = 3;
                            Debugger.Log(level: 1, "UI Rendering warning",
                                $"Thread {NativeMethods.GetCurrentThreadId()}(Name = {Thread.CurrentThread.Name}) is re-rendering in RenderDesync state for this frame over 3 times! (Timestamp = ${data.CurrentRenderTimestamp})\n");
                        }
                    }
                }
                if (debugMode && ++retryTimes > 3 && layoutDesyncTimes <= 1 && renderDesyncTimes <= 1)
                {
                    retryTimes = 3;
                    Debugger.Log(level: 1, "UI Rendering warning",
                        $"Thread {NativeMethods.GetCurrentThreadId()}(Name = {Thread.CurrentThread.Name}) is re-rendering for this frame over 3 times! (Timestamp = ${data.CurrentRenderTimestamp})\n");
                }

                D2D1DeviceContext? deviceContext = host.BeginDraw();
                if (deviceContext is null || deviceContext.IsDisposed)
                    return true;

                ClearTypeSwitcher.SetClearType(deviceContext, false);
                result = Render_All(host, deviceContext, in data);
                renderResult = result.RenderResult;
            } while (!renderResult.IsSuccessed());

            return result.Presented;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected virtual void RenderPageBackground(in RegionalRenderingContext context, in WindowRenderingData data)
        => RenderPageBackground(context);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected virtual void RenderPageBackground(in RegionalRenderingContext context)
        => context.Clear(_windowBaseColor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected virtual RenderResult RenderPage(in RegionalRenderingContext context, in WindowRenderingData data)
    {
        bool force = context.IsForceRendering;
        if (force)
            RenderPageBackground(context, in data);

        RenderResult result;
        using (CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope())
            result = UIElementHelper.RenderElementsUnsafe(in scope.GetReferenceOfFirstElement(),
                scope.Count, context,
                data.CreateRenderInformation(force));
        if (result.ShouldImmediatelyReturn())
            return result;
        return result | UIElementHelper.RenderElement(_overlayElement, context, data.CreateRenderInformation(ignoreNeedRefresh: force || context.HasAnyDirtyArea()));
    }

    protected virtual void ClearDCForTitle(D2D1DeviceContext deviceContext)
    {
        if (_isIntegratedMaterial)
        {
            deviceContext.Clear();
            return;
        }
        GraphicsUtils.ClearAndFill(deviceContext, UnsafeHelper.AddTypedOffset(ref UnsafeHelper.GetArrayDataReference(_brushes), (nuint)Brush.TitleBackBrush), _clearDCColor);
    }

    protected virtual void RenderTitle(D2D1DeviceContext deviceContext, DirtyAreaCollector collector, bool force, in WindowRenderingData data)
    {
        if (_isIntegratedMaterial)
            return;
        ref D2D1Brush brushesRef = ref UnsafeHelper.GetArrayDataReference(_brushes);
        Vector2 dpiScaleFactor = _dpiScaleFactor;

        BitVector64 TitleBarButtonChangedStatus = _titleBarButtonChangedStatus;
        BitVector64 titleBarStates = _titleBarStates;
        _titleBarButtonChangedStatus.Reset();
        #region 繪製標題
        if (force)
        {
            DWriteTextLayout? titleLayout = Interlocked.Exchange(ref _titleLayout, null);
            if (titleLayout is null || (Interlocked.Exchange(ref _updateFlags, Booleans.FalseLong) & (long)UpdateFlags.ChangeTitle) == (long)UpdateFlags.ChangeTitle)
            {
                DWriteFactory factory = SharedResources.DWriteFactory;
                DWriteTextFormat? titleFormat = titleLayout;
                if (titleFormat is null || titleFormat.IsDisposed)
                {
                    titleFormat = factory.CreateTextFormat(_resourceProvider!.FontName, UIConstants.TitleFontSize);
                    titleFormat.ParagraphAlignment = DWriteParagraphAlignment.Center;
                }
                titleLayout = GraphicsUtils.CreateCustomTextLayout(Title, titleFormat, 26);
                titleFormat.Dispose();
            }
            ClearDCForTitle(deviceContext);
            if (titleBarStates[0])
            {
                RectF titleBarRect = RenderingHelper.RoundInPixel(data.Layout.TitleBarBounds, dpiScaleFactor);
                deviceContext.PushAxisAlignedClip(titleBarRect, D2D1AntialiasMode.Aliased);
                deviceContext.DrawTextLayout(new PointF(7.5f, 1.5f),
                    titleLayout, UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.TitleForeBrush));
                deviceContext.PopAxisAlignedClip();
            }
            DisposeHelper.NullSwapOrDispose(ref _titleLayout, titleLayout);
        }
        BitVector64 TitleBarButtonStatus = _titleBarButtonStatus;
        FontIconResources iconStorer = FontIconResources.Instance;
        if (HasSizableBorder)
        {
            if (titleBarStates[1] && (TitleBarButtonChangedStatus[0] || force))
            {
                RectF minRect = RenderingHelper.RoundInPixel(data.Layout.MinimizeButtonBounds, dpiScaleFactor);
                deviceContext.PushAxisAlignedClip(minRect, D2D1AntialiasMode.Aliased);
                if (!force)
                    ClearDCForTitle(deviceContext);
                DebugHelper.ThrowUnless((nuint)Brush.TitleForeDeactiveBrush - 1 == (nuint)Brush.TitleForeBrush);
                iconStorer.RenderMinimizeButton(deviceContext, (RectangleF)minRect,
                    UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.TitleForeDeactiveBrush - MathHelper.BooleanToNativeUnsigned(TitleBarButtonStatus[0])));
                deviceContext.PopAxisAlignedClip();
                collector.MarkAsDirty(minRect);
            }
            if (titleBarStates[2] && (TitleBarButtonChangedStatus[1] || force))
            {
                RectF maxRect = RenderingHelper.RoundInPixel(data.Layout.MaximizeButtonBounds, dpiScaleFactor);
                deviceContext.PushAxisAlignedClip(maxRect, D2D1AntialiasMode.Aliased);
                if (!force)
                {
                    ClearDCForTitle(deviceContext);
                }
                DebugHelper.ThrowUnless((nuint)Brush.TitleForeDeactiveBrush - 1 == (nuint)Brush.TitleForeBrush);
                D2D1Brush foreBrush = UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.TitleForeDeactiveBrush - MathHelper.BooleanToNativeUnsigned(TitleBarButtonStatus[1]));
                if (_isMaximized)
                    iconStorer.RenderRestoreButton(deviceContext, (RectangleF)maxRect, foreBrush);
                else
                    iconStorer.RenderMaximizeButton(deviceContext, (RectangleF)maxRect, foreBrush);
                collector.MarkAsDirty(maxRect);
                deviceContext.PopAxisAlignedClip();
            }
        }
        if (TitleBarButtonChangedStatus[2] || force)
        {
            RectF closeRect = RenderingHelper.RoundInPixel(data.Layout.CloseButtonBounds, dpiScaleFactor);
            deviceContext.PushAxisAlignedClip(closeRect, D2D1AntialiasMode.Aliased);
            if (!force)
            {
                ClearDCForTitle(deviceContext);
            }
            DebugHelper.ThrowUnless((nuint)Brush.TitleForeDeactiveBrush + 1 == (nuint)Brush.TitleCloseButtonActiveBrush);
            iconStorer.RenderCloseButton(deviceContext, (RectangleF)closeRect,
                    UnsafeHelper.AddTypedOffset(ref brushesRef, (nuint)Brush.TitleForeDeactiveBrush + MathHelper.BooleanToNativeUnsigned(TitleBarButtonStatus[2])));
            deviceContext.PopAxisAlignedClip();
            collector.MarkAsDirty(closeRect);
        }
        #endregion
    }
    #endregion

    #region Event Handlers
    private void SystemEvents_DisplaySettingsChanging(object? sender, EventArgs e)
        => GetRenderingController()?.Lock();

    private void SystemEvents_DisplaySettingsChanged(object? sender, EventArgs e)
    {
        RenderingController? controller = GetRenderingController();
        if (controller is null)
            return;
        InvalidateLayoutCoreUnchecked(controller, ref _sizeModeState);
        controller.Unlock();
    }

    private void SystemEvents_SessionSwitch(object sender, SessionSwitchEventArgs e)
    {
        switch (e.Reason)
        {
            case SessionSwitchReason.SessionLock:
                GetRenderingController()?.Lock();
                break;
            case SessionSwitchReason.SessionUnlock:
                {
                    RenderingController? controller = GetRenderingController();
                    if (controller is not null)
                    {
                        InvalidateLayoutCoreUnchecked(controller, ref _sizeModeState);
                        controller.Unlock();
                    }
                }
                break;
        }
    }

    private void SystemEvents_PowerModeChanged(object sender, PowerModeChangedEventArgs e)
    {
        switch (e.Mode)
        {
            case PowerModes.Suspend:
                GetRenderingController()?.Lock();
                break;
            case PowerModes.Resume:
                {
                    RenderingController? controller = GetRenderingController();
                    if (controller is not null)
                    {
                        InvalidateLayoutCoreUnchecked(controller, ref _sizeModeState);
                        controller.Unlock();
                    }
                }
                break;
        }
    }
    #endregion

    #region Public Methods

    private void ResetBlur()
    {
        MaterialHelper.ResetBlur(this);
    }

    protected override void OnResized()
    {
        base.OnResized();
        InvalidateLayout();
    }

    private void UpdateFirstTime()
    {
        RenderingController controller = new RenderingController(this, GetWindowFps(Handle));
        if (_isSystemPrepareBoosting)
            controller.SetSystemBoosting(true);
        Atomics.Write(ref _controller, controller);
        UpdateCoreUnchecked(controller);
    }

    [Inline(InlineBehavior.Remove)]
    private static void RefreshCoreUnchecked(RenderingController controller) => controller.RequestUpdate(false);

    [Inline(InlineBehavior.Remove)]
    private static void RefreshCore(RenderingController? controller)
    {
        if (controller is null)
            return;
        RefreshCoreUnchecked(controller);
    }

    [Inline(InlineBehavior.Remove)]
    private static void UpdateCoreUnchecked(RenderingController controller) => controller.RequestUpdate(true);

    [Inline(InlineBehavior.Remove)]
    private static void UpdateCore(RenderingController? controller)
    {
        if (controller is null)
            return;
        UpdateCoreUnchecked(controller);
    }

    [Inline(InlineBehavior.Remove)]
    private static void InvalidateLayoutCoreUnchecked(RenderingController controller, ref bool sizeModeState)
        => controller.RequestUpdateAndResize(Volatile.Read(ref sizeModeState));

    [Inline(InlineBehavior.Remove)]
    private static void InvalidateLayoutCore(RenderingController? controller, ref bool sizeModeState)
    {
        if (controller is null)
            return;
        InvalidateLayoutCoreUnchecked(controller, ref sizeModeState);
    }

    [Inline(InlineBehavior.Remove)]
    private static BatchUpdateScope EnterBatchUpdateScopeCore(RenderingController? controller)
    {
        if (controller is null)
            return default;
        return new BatchUpdateScope(controller);
    }

    [Inline(InlineBehavior.Remove)]
    private static CriticalUpdateScope EnterCriticalUpdateScopeCore(RenderingController? controller)
    {
        if (controller is null)
            return default;
        return new CriticalUpdateScope(controller);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeDpi_RenderingPart(PointU dpi, Vector2 dpiScaleFactorInversed, Vector2 dpiScaleFactor)
    {
        SimpleGraphicsHost? host = Atomics.Read(ref _host);
        if (host is null || host.IsDisposed)
            return;
        RenderingController? controller = GetRenderingController();
        if (controller is null)
            return;
        using CriticalUpdateScope scope = EnterCriticalUpdateScopeCore(controller);
        lock (_syncLock)
        {
            host.GetDeviceContext().Dpi = new PointF(dpi.X, dpi.Y);
            WindowMessageLoop.InvokeAsync(
                static (window, tuple) => window.OnDpiChangedForElements(new DpiChangedEventArgs(tuple.dpi, tuple.dpiScaleFactorInversed, tuple.dpiScaleFactor)),
                this, (dpi, dpiScaleFactorInversed, dpiScaleFactor));
        }
        InvalidateLayoutCoreUnchecked(controller, ref _sizeModeState);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnWindowStateChangedRenderingPart(in WindowStateChangedEventArgs args)
    {
        RenderingController? controller = GetRenderingController();
        if (controller is null)
            return;
        switch (args.NewState)
        {
            case WindowState.Maximized:
                {
                    controller.RequestUpdate(true);
                    if (args.OldState == WindowState.Minimized)
                        controller.Unlock();
                }
                break;
            case WindowState.Normal:
                {
                    controller.RequestUpdate(true);
                    if (args.OldState == WindowState.Minimized)
                        controller.Unlock();
                }
                break;
            case WindowState.Minimized:
                {
                    controller.Lock();
                }
                break;
        }
    }
    #endregion

    #region Normal Methods
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetElementFromPoint(Point point, [NotNullWhen(true)] out UIElement? result, out Point localPoint)
    {
        UIElement? element = GetOverlayElement();
        if (element is not null && element.Bounds.Contains(point))
            return Core(element, point, out result, out localPoint);

        using (CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope())
        {
            ref readonly UIElement? scopeRef = ref scope.GetReferenceOfFirstElement();
            for (int i = 0, count = scope.Count; i < count; i++)
            {
                element = UnsafeHelper.AddTypedOffsetAsReadOnly(in scopeRef, i);
                if (element is not null && element.Bounds.Contains(point))
                    return Core(element, point, out result, out localPoint);
            }
        }
        result = null;
        localPoint = default;
        return false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static bool Core(UIElement element, Point point, [NotNullWhen(true)] out UIElement? result, out Point localPoint)
        {
        Found:
            if (element is not IElementContainer container)
                goto Exit;

            if (element is IRenderWindow window)
                point = window.PageToInnerPage(point);
            else
                point = element.PageToLocal(point);

            using (ArrayPool<UIElement?>.RentScope scope = ArrayPool<UIElement?>.Shared.EnterRentScopeAndCapture(container.GetActiveElements()))
            {
                ref readonly UIElement? scopeRef = ref scope.GetReferenceOfFirstElement();
                for (int i = 0, count = scope.Count; i < count; i++)
                {
                    UIElement? child = UnsafeHelper.AddTypedOffsetAsReadOnly(in scopeRef, i);
                    if (child is null || !child.Bounds.Contains(point))
                        continue;
                    element = child;
                    goto Found;
                }
            }
            goto Exit;

        Exit:
            result = element;
            localPoint = point;
            return true;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetElementFromPoint(PointF point, [NotNullWhen(true)] out UIElement? result, out PointF localPoint)
    {
        UIElement? element = GetOverlayElement();
        if (element is not null && element.Bounds.Contains(point))
            return Core(element, point, out result, out localPoint);

        using (CacheStore<UIElement?>.Scope scope = EnterActiveElementsCacheScope())
        {
            ref readonly UIElement? scopeRef = ref scope.GetReferenceOfFirstElement();
            for (int i = 0, count = scope.Count; i < count; i++)
            {
                element = UnsafeHelper.AddTypedOffsetAsReadOnly(in scopeRef, i);
                if (element is not null && element.Bounds.Contains(point))
                    return Core(element, point, out result, out localPoint);
            }
        }
        result = null;
        localPoint = default;
        return false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static bool Core(UIElement element, PointF point, [NotNullWhen(true)] out UIElement? result, out PointF localPoint)
        {
        Found:
            if (element is not IElementContainer container)
                goto Exit;

            if (element is IRenderWindow window)
                point = window.PageToInnerPage(point);
            else
                point = element.PageToLocal(point);

            using (ArrayPool<UIElement?>.RentScope scope = ArrayPool<UIElement?>.Shared.EnterRentScopeAndCapture(container.GetActiveElements()))
            {
                ref readonly UIElement? scopeRef = ref scope.GetReferenceOfFirstElement();
                for (int i = 0, count = scope.Count; i < count; i++)
                {
                    UIElement? child = UnsafeHelper.AddTypedOffsetAsReadOnly(in scopeRef, i);
                    if (child is not null && child.Bounds.Contains(point))
                    {
                        element = child;
                        goto Found;
                    }
                }
            }
            goto Exit;

        Exit:
            result = element;
            localPoint = element.PageToLocal(point);
            return true;
        }
    }

    public BatchUpdateScope EnterBatchUpdateScope() => EnterBatchUpdateScopeCore(GetRenderingController());

    public CriticalUpdateScope EnterCriticalUpdateScope() => EnterCriticalUpdateScopeCore(GetRenderingController());

    public void InvalidateLayout() => InvalidateLayoutCore(GetRenderingController(), ref _sizeModeState);

    public void Update() => UpdateCore(GetRenderingController());

    public void Refresh() => RefreshCore(GetRenderingController());

    public void ChangeFocusElement(UIElement? element)
    {
        if (element is not IFocusChangedHandler handler)
        {
            lock (_syncLock)
                ClearFocusElementCore();
        }
        else
        {
            lock (_syncLock)
                ChangeFocusElementCore(element, handler);
        }
    }

    protected void ClearFocusElement()
    {
        lock (_syncLock)
            ClearFocusElementCore();
    }

    public void ClearFocusElement(UIElement? elementForValidation)
    {
        lock (_syncLock)
            ClearFocusElementCore(elementForValidation);
    }

    private void ChangeFocusElementCore(UIElement element, IFocusChangedHandler handler)
    {
        ref GCHandle elementRef = ref _focusElementRef;
        if (elementRef.IsAllocated)
        {
            object? target = elementRef.Target;
            if (!ReferenceEquals(element, target) && target is IFocusChangedHandler oldHandler)
                oldHandler.OnFocusChanged(new FocusChangedEventArgs(State: false, FocusedElement: null));
            handler.OnFocusChanged(new FocusChangedEventArgs(State: true, FocusedElement: element));
            elementRef.Target = element;
        }
        else
        {
            handler.OnFocusChanged(new FocusChangedEventArgs(State: true, FocusedElement: element));
            elementRef = GCHandle.Alloc(element, GCHandleType.Weak);
        }
    }

    private void ClearFocusElementCore()
    {
        ref GCHandle elementRef = ref _focusElementRef;
        if (elementRef.IsAllocated)
        {
            object? target = elementRef.Target;
            if (target is IFocusChangedHandler oldHandler)
                oldHandler.OnFocusChanged(new FocusChangedEventArgs(State: false, FocusedElement: null));
            elementRef.Target = null;
        }
    }

    private void ClearFocusElementCore(UIElement? elementForValidation)
    {
        ref GCHandle elementRef = ref _focusElementRef;
        if (elementRef.IsAllocated)
        {
            object? target = elementRef.Target;
            if (!ReferenceEquals(target, elementForValidation))
                return;

            if (target is IFocusChangedHandler oldHandler)
                oldHandler.OnFocusChanged(new FocusChangedEventArgs(State: false, FocusedElement: null));
            elementRef.Target = null;
        }
    }

    private void ChangeLastMouseDownHitElement(UIElement? element, MouseButtons buttons)
    {
        if (element is null)
        {
            lock (_syncLock)
                ClearCore(buttons);
        }
        else
        {
            lock (_syncLock)
                ChangeCore(element, buttons);
        }

        void ChangeCore(UIElement element, MouseButtons buttons)
        {
            ref GCHandle recordedHitElementArrayRef = ref UnsafeHelper.GetArrayDataReference(_recordedMouseDownHitElementRefs);
            if (buttons.HasFlagFast((MouseButtons)0b0000001))
                ChangeTarget(ref recordedHitElementArrayRef, element);
            if (buttons.HasFlagFast((MouseButtons)0b0000010))
                ChangeTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 1), element);
            if (buttons.HasFlagFast((MouseButtons)0b0000100))
                ChangeTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 2), element);
            if (buttons.HasFlagFast((MouseButtons)0b0001000))
                ChangeTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 3), element);
            if (buttons.HasFlagFast((MouseButtons)0b0010000))
                ChangeTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 4), element);
            if (buttons.HasFlagFast((MouseButtons)0b0100000))
                ChangeTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 5), element);
            if (buttons.HasFlagFast((MouseButtons)0b1000000))
                ChangeTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 6), element);
        }

        void ClearCore(MouseButtons buttons)
        {
            ref GCHandle recordedHitElementArrayRef = ref UnsafeHelper.GetArrayDataReference(_recordedMouseDownHitElementRefs);
            if (buttons.HasFlagFast((MouseButtons)0b0000001))
                ClearTarget(ref recordedHitElementArrayRef);
            if (buttons.HasFlagFast((MouseButtons)0b0000010))
                ClearTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 1));
            if (buttons.HasFlagFast((MouseButtons)0b0000100))
                ClearTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 2));
            if (buttons.HasFlagFast((MouseButtons)0b0001000))
                ClearTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 3));
            if (buttons.HasFlagFast((MouseButtons)0b0010000))
                ClearTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 4));
            if (buttons.HasFlagFast((MouseButtons)0b0100000))
                ClearTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 5));
            if (buttons.HasFlagFast((MouseButtons)0b1000000))
                ClearTarget(ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 6));
        }

        static void ChangeTarget(ref GCHandle handle, UIElement element)
        {
            if (handle.IsAllocated)
                handle.Target = element;
            else
                handle = GCHandle.Alloc(element, GCHandleType.Weak);
        }

        static void ClearTarget(ref GCHandle handle)
        {
            if (handle.IsAllocated)
                handle.Target = null;
        }
    }

    private void GetAndClearLastMouseDownHitElements(ref ArrayPool<UIElement?>.RentScope scope, MouseButtons buttons)
    {
        lock (_syncLock)
        {
            ref GCHandle recordedHitElementArrayRef = ref UnsafeHelper.GetArrayDataReference(_recordedMouseDownHitElementRefs);
            if (buttons.HasFlagFast((MouseButtons)0b0000001))
                GetAndClearTarget(ref scope, ref recordedHitElementArrayRef);
            if (buttons.HasFlagFast((MouseButtons)0b0000010))
                GetAndClearTarget(ref scope, ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 1));
            if (buttons.HasFlagFast((MouseButtons)0b0000100))
                GetAndClearTarget(ref scope, ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 2));
            if (buttons.HasFlagFast((MouseButtons)0b0001000))
                GetAndClearTarget(ref scope, ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 3));
            if (buttons.HasFlagFast((MouseButtons)0b0010000))
                GetAndClearTarget(ref scope, ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 4));
            if (buttons.HasFlagFast((MouseButtons)0b0100000))
                GetAndClearTarget(ref scope, ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 5));
            if (buttons.HasFlagFast((MouseButtons)0b1000000))
                GetAndClearTarget(ref scope, ref UnsafeHelper.AddTypedOffset(ref recordedHitElementArrayRef, 6));
        }

        static void GetAndClearTarget(ref ArrayPool<UIElement?>.RentScope scope, ref GCHandle handle)
        {
            if (handle.IsAllocated)
            {
                if (handle.Target is UIElement target && !scope.Contains(target))
                {
                    int count = scope.Count;
                    scope.Resize(count + 1);
                    scope[count] = target;
                }
                handle.Target = null;
            }
        }
    }

    private void ChangeLastMouseMoveHitElement(UIElement? element, in MouseEventArgs args)
    {
        if (element is null)
        {
            lock (_syncLock)
                ClearCore(args);
        }
        else
        {
            lock (_syncLock)
                ChangeCore(element, args);
        }

        void ChangeCore(UIElement element, in MouseEventArgs args)
        {
            ref GCHandle elementRef = ref _lastMouseMoveHitElementRef;
            if (elementRef.IsAllocated)
            {
                object? target = elementRef.Target;
                if (!ReferenceEquals(element, target) && target is UIElement lastHitElement && target is IMouseTrackHandler handler)
                    DoEvent(lastHitElement, handler, args);
                elementRef.Target = element;
            }
            else
            {
                elementRef = GCHandle.Alloc(element, GCHandleType.Weak);
            }
        }

        void ClearCore(in MouseEventArgs args)
        {
            ref GCHandle elementRef = ref _lastMouseMoveHitElementRef;
            if (elementRef.IsAllocated)
            {
                object? target = elementRef.Target;
                if (target is UIElement lastHitElement && target is IMouseTrackHandler handler)
                    DoEvent(lastHitElement, handler, args);
                elementRef.Target = null;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void DoEvent(UIElement element, IMouseTrackHandler handler, in MouseEventArgs args)
            => handler.OnMouseLeave(new MouseEventArgs(
                element.PageToLocal(element.GlobalPageToLocalPage(WindowToPage(args.Location))),
                args.Buttons,
                args.Delta
                ));

    }

    public void ChangeOverlayElement(UIElement? element)
    {
        WindowMessageLoop.InvokeAsync(Core, this, element);

        static void Core(CoreWindow _this, UIElement? element)
        {
            using BatchUpdateScope scope = _this.EnterBatchUpdateScope();
            UIElement? oldElement;
            lock (_this._syncLock)
            {
                oldElement = Cells.Exchange(ref _this._overlayElement, element);
                _this.OnOverlayLayerChanged(element, oldElement);
            }
            _this.InvalidateLayout();
            _this.OnOverlayElementChanged(new OverlayElementChangedEventArgs(oldElement, element));
        }
    }

    public Task<UIElement?> ChangeOverlayElementAsync(UIElement? element)
    {
        return WindowMessageLoop.InvokeTaskAsync(Core, this, element);

        static UIElement? Core(CoreWindow _this, UIElement? element)
        {
            using BatchUpdateScope scope = _this.EnterBatchUpdateScope();
            UIElement? oldElement;
            lock (_this._syncLock)
            {
                oldElement = Cells.Exchange(ref _this._overlayElement, element);
                _this.OnOverlayLayerChanged(element, oldElement);
            }
            _this.InvalidateLayout();
            _this.OnOverlayElementChanged(new OverlayElementChangedEventArgs(oldElement, element));
            return oldElement;
        }
    }

    public void ChangeOverlayElement(UIElement? element, UIElement? oldElement)
    {
        WindowMessageLoop.InvokeAsync(Core, this, element, oldElement);

        static void Core(CoreWindow _this, UIElement? element, UIElement? oldElement)
        {
            using BatchUpdateScope scope = _this.EnterBatchUpdateScope();
            lock (_this._syncLock)
            {
                if (!ReferenceEquals(_this._overlayElement, oldElement))
                    return;
                _this._overlayElement = element;

                _this.OnOverlayLayerChanged(element, oldElement);
            }
            _this.InvalidateLayout();
            _this.OnOverlayElementChanged(new OverlayElementChangedEventArgs(oldElement, element));
        }
    }

    private void OnOverlayLayerChanged(UIElement? element, UIElement? oldElement)
    {
        ClearFocusElementCore();
        if (element is null)
        {
            ref GCHandle recordedElementRef = ref _recordedLastMouseMoveHitElementRef;
            if (recordedElementRef.IsAllocated && recordedElementRef.Target is object target)
            {
                ref GCHandle elementRef = ref _lastMouseMoveHitElementRef;
                if (elementRef.IsAllocated)
                    elementRef.Target = target;
                else
                    elementRef = GCHandle.Alloc(target, GCHandleType.Weak);
                recordedElementRef.Target = null;
            }
        }
        else if (oldElement is null)
        {
            ref GCHandle elementRef = ref _lastMouseMoveHitElementRef;
            if (elementRef.IsAllocated && elementRef.Target is object target)
            {
                ref GCHandle recordedElementRef = ref _recordedLastMouseMoveHitElementRef;
                if (recordedElementRef.IsAllocated)
                    recordedElementRef.Target = target;
                else
                    recordedElementRef = GCHandle.Alloc(target, GCHandleType.Weak);
            }
        }
        OnMouseMove(new MouseEventArgs(ScreenToWindow(MouseHelper.GetMousePosition())));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CloseOverlayElement(UIElement elementForValidate)
        => ChangeOverlayElement(null, elementForValidate);

    protected unsafe void ApplyTheme(IThemeResourceProvider provider)
    {
        RenderingController? controller = GetRenderingController();
        if (controller is not null)
        {
            controller.Lock();
            controller.WaitForRendering();
        }
        try
        {
            lock (_syncLock)
            {
                SimpleGraphicsHost? host = Atomics.Read(ref _host);
                if (host is null || host.IsDisposed)
                    return;
                DisposeHelper.SwapDisposeAtomicWeak(ref _resourceProvider, provider);
                ApplyThemeCore(provider);
                if (TryGetWindowListSnapshot(_childrenReferenceList, out NativeMemoryPool? pool,
                    out TypedNativeMemoryBlock<GCHandle> handles, out int count))
                {
                    try
                    {
                        DebugHelper.ThrowIf(count <= 0);
                        GCHandle* ptr = handles.NativePointer;
                        for (int i = 0; i < count; i++)
                        {
                            GCHandle handle = ptr[i];
                            if (!handle.IsAllocated || handle.Target is not CoreWindow window || window.IsDisposed)
                                continue;
                            window.ApplyTheme(provider.Clone());
                        }
                    }
                    finally
                    {
                        pool.Return(handles);
                    }
                }
            }
        }
        finally
        {
            if (controller is not null)
            {
                InvalidateLayoutCoreUnchecked(controller, ref _sizeModeState);
                controller.Unlock();
            }
        }
    }
    #endregion

    #region Static Methods
    internal static unsafe void NotifyThemeChanged(IThemeContext themeContext)
    {
        if (!TryGetWindowListSnapshot(_rootWindowList, out NativeMemoryPool? pool,
                out TypedNativeMemoryBlock<GCHandle> handles, out int count))
            return;
        try
        {
            DebugHelper.ThrowIf(count <= 0);
            GCHandle* ptr = handles.NativePointer;
            for (int i = 0; i < count; i++)
            {
                GCHandle handle = ptr[i];
                if (!handle.IsAllocated || handle.Target is not CoreWindow window || window.IsDisposed)
                    continue;
                D2D1DeviceContext? deviceContext = window._deviceContext;
                if (deviceContext is null || deviceContext.IsDisposed)
                    continue;
                window.ApplyTheme(ThemeResourceProvider.CreateResourceProvider(window, themeContext));
            }
        }
        finally
        {
            pool.Return(handles);
        }
    }

    private static unsafe bool TryGetWindowListSnapshot(SyncList<GCHandle, UnwrappableList<GCHandle>> windowList,
        [NotNullWhen(true)] out NativeMemoryPool? pool, [NotNullWhen(true)] out TypedNativeMemoryBlock<GCHandle> handles, out int count)
    {
        using (var scope = windowList.EnterLockScope())
        {
            UnwrappableList<GCHandle> unwrappedList = windowList.Items;
            count = unwrappedList.Count;
            if (count <= 0)
                goto Failed;
            pool = NativeMemoryPool.Shared;
            count -= ClearInvalidHandles(pool, unwrappedList, count);
            if (count <= 0)
                goto Failed;
            handles = pool.Rent<GCHandle>(count);
            ref readonly GCHandle arrayRef = ref UnsafeHelper.GetArrayDataReference(unwrappedList.Unwrap());
            UnsafeHelper.CopyBlockUnaligned(ref UnsafeHelper.AsRef((byte*)handles.NativePointer),
                in UnsafeHelper.As<GCHandle, byte>(ref UnsafeHelper.AsRefIn(in arrayRef)), (uint)(count * sizeof(GCHandle)));
            return true;
        }

    Failed:
        pool = null;
        handles = TypedNativeMemoryBlock<GCHandle>.Empty;
        return false;

        static int ClearInvalidHandles(NativeMemoryPool pool, UnwrappableList<GCHandle> list, int count)
        {
            TypedNativeMemoryBlock<int> removeIndicesBuffer = pool.Rent<int>(count);
            try
            {
                int* removeIndicesPtr = removeIndicesBuffer.NativePointer;
                int removeIndicesCount = 0;
                {
                    ref GCHandle handleRef = ref UnsafeHelper.GetArrayDataReference(list.Unwrap());
                    for (int i = 0; i < count; i++)
                    {
                        GCHandle handle = UnsafeHelper.AddTypedOffset(ref handleRef, i);
                        if (!handle.IsAllocated || handle.Target is not CoreWindow window || window.IsDisposed)
                        {
                            handle.Free();
                            removeIndicesPtr[removeIndicesCount++] = i;
                        }
                    }
                }
                for (int j = removeIndicesCount - 1; j >= 0; j--)
                {
                    // 從最後面開始減，提高效能
                    list.RemoveAt(removeIndicesPtr[j]);
                }
                DebugHelper.ThrowIf(removeIndicesCount > count);
                return removeIndicesCount;
            }
            finally
            {
                pool.Return(removeIndicesBuffer);
            }
        }
    }
    #endregion
}
