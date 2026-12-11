using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

using RiceTea.Core;
using RiceTea.Core.Buffers;
using RiceTea.Core.Extensions;
using RiceTea.Core.Helpers;
using RiceTea.Core.Threading;

using ShioUI.Traits;
using ShioUI.Windows;

namespace ShioUI.Utils;

public sealed partial class UIElementActiveCollection : ICollection, ICollection<UIElement>, ILockableEnumerable<UIElement>, ICheckableDisposable
{
    private readonly Dictionary<UIElement, bool> _filters = new Dictionary<UIElement, bool>();
    private readonly List<UIElement> _list = new List<UIElement>();
    private readonly ActiveElementsView _activeView;
    private readonly Lock _lock = new Lock();
    private readonly IElementContainer _owner;

    private nuint _disposed;

    public event EventHandler? Changed;

    public bool IsDisposed => Atomics.Read(ref _disposed) != default;

    public int Count
    {
        get
        {
            using var scope = EnterLockScope();
            return _filters.Count;
        }
    }

    public ActiveElementsView ActiveElements => _activeView;

    public UIElementActiveCollection AllElements => this;

    public IElementContainer Owner => _owner;

    public UIElementActiveCollection(IElementContainer owner)
    {
        _owner = owner;
        _activeView = new ActiveElementsView(this);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UIElementActiveCollection RegisterWindowRefreshWhenActiveElementsChanged()
    {
        ActiveElements.Changed += EventHandler;
        return this;

        static void EventHandler(object? sender, EventArgs e)
        {
            if (sender is not ActiveElementsView view)
                return;

            view.Owner.Owner.RootWindow.Refresh();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Lock.Scope EnterLockScope() => _lock.EnterScope();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UIElement? FirstOrDefault()
    {
        using var scope = EnterLockScope();
        return _list.FirstOrDefault();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UIElement? LastOrDefault()
    {
        using var scope = EnterLockScope();
        return _list.LastOrDefault();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(UIElement element) => Add(element, active: true);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(UIElement element, bool active)
    {
        using var scope = EnterLockScope();
        if (!_filters.TryAdd(element, active))
            return;
        _list.Add(element);
        element.Parent = _owner;
        Changed?.Invoke(this, EventArgs.Empty);
        if (active)
            _activeView.OnChanged();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetActive(UIElement element, bool active)
    {
        using var scope = EnterLockScope();
        Dictionary<UIElement, bool> filters = _filters;
        if (filters.TryGetValue(element, out bool currentActive) && currentActive != active)
        {
            filters[element] = active;
            _activeView.OnChanged();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddRange(params UIElement[] elements)
    {
        int length = elements.Length;
        if (length <= 0)
            return;

        using var scope = EnterLockScope();
        IElementContainer owner = _owner;
        Dictionary<UIElement, bool> filters = _filters;
        List<UIElement> list = _list;
        ref readonly UIElement elementsRef = ref UnsafeHelper.GetArrayDataReference(elements);

        bool anyAdded = false;
        int i = 0;
        do
        {
            UIElement element = UnsafeHelper.AddTypedOffsetAsReadOnly(in elementsRef, i);
            if (!filters.TryAdd(element, true))
                continue;
            list.Add(element);
            element.Parent = owner;
            anyAdded = true;
        } while (++i < length);

        if (!anyAdded)
            return;

        Changed?.Invoke(this, EventArgs.Empty);
        _activeView.OnChanged();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddRange<TElements>(TElements elements) where TElements : IEnumerable<UIElement>
    {
        IElementContainer owner = _owner;

        using ArrayPool<UIElement>.RentScope rentScope = ArrayPool<UIElement>.Shared.EnterRentScopeAndCapture(elements);

        using var scope = EnterLockScope();
        Dictionary<UIElement, bool> filters = _filters;
        List<UIElement> list = _list;
        bool anyAdded = false;
        foreach (UIElement element in rentScope)
        {
            if (!filters.TryAdd(element, true))
                continue;
            list.Add(element);
            element.Parent = owner;
            anyAdded = true;
        }

        if (!anyAdded)
            return;

        Changed?.Invoke(this, EventArgs.Empty);
        _activeView.OnChanged();
    }

    public void Clear()
    {
        using var scope = EnterLockScope();

        Dictionary<UIElement, bool> filters = _filters;
        List<UIElement> list = _list;
        bool anyRemoved = list.Count > 0, anyActiveRemoved = false;
        try
        {
            CoreWindow window = _owner.RootWindow;
            foreach (UIElement element in list)
            {
                if (filters.TryGetValue(element, out bool active) && active)
                    anyActiveRemoved = true;
                element.Parent = window;
            }
        }
        finally
        {
            list.Clear();
            filters.Clear();
        }
        if (anyRemoved)
        {
            Changed?.Invoke(this, EventArgs.Empty);
            if (anyActiveRemoved)
                _activeView.OnChanged();
        }
    }

    public bool Contains(UIElement item)
    {
        using var scope = EnterLockScope();
        return _list.Contains(item);
    }

    public void CopyTo(UIElement[] array, int arrayIndex)
    {
        using var scope = EnterLockScope();
        _list.CopyTo(array, arrayIndex);
    }

    public Enumerator GetEnumerator() => new Enumerator(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Remove(UIElement element)
    {
        using var scope = EnterLockScope();
        if (!_filters.Remove(element, out bool currentActive))
            return false;
        bool check = _list.Remove(element);
        DebugHelper.ThrowUnless(check);
        element.Parent = _owner.RootWindow;
        Changed?.Invoke(this, EventArgs.Empty);
        if (currentActive)
            _activeView.OnChanged();
        return true;
    }

    bool ICollection<UIElement>.IsReadOnly => false;

    object ICollection.SyncRoot => this;

    bool ICollection.IsSynchronized => false;

    IEnumerator<UIElement> ILockableEnumerable<UIElement>.GetEnumeratorWithoutLock() => _list.GetEnumerator();

    IEnumerator<UIElement> IEnumerable<UIElement>.GetEnumerator() => GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    void ICollection.CopyTo(Array array, int index)
    {
        using var scope = EnterLockScope();
        ((ICollection)_list).CopyTo(array, index);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void DisposeCore(bool disposing)
    {
        if (Atomics.Exchange(ref _disposed, UnsafeHelper.GetMaxValue<nuint>()) != 0)
            return;

        using var scope = EnterLockScope();
        if (disposing)
        {
            foreach (UIElement element in _list)
                element.Dispose();
        }
        else
        {
            _filters.Clear();
            _list.Clear();
        }
    }

    ~UIElementActiveCollection() => DisposeCore(disposing: false);

    public void Dispose()
    {
        DisposeCore(disposing: true);
        GC.SuppressFinalize(this);
    }
}
