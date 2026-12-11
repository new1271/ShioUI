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

public sealed partial class UIElementCollection : ICollection, ICollection<UIElement>, ILockableEnumerable<UIElement>, ICheckableDisposable
{
    private readonly HashSet<UIElement> _filters = new HashSet<UIElement>();
    private readonly List<UIElement> _list = new List<UIElement>();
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

    public UIElementCollection ActiveElements => this;

    public UIElementCollection AllElements => this;

    public IElementContainer Owner => _owner;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UIElementCollection RegisterWindowRefreshWhenActiveElementsChanged()
    {
        Changed += EventHandler;
        return this;

        static void EventHandler(object? sender, EventArgs e)
        {
            if (sender is not UIElementCollection collection)
                return;

            collection.Owner.RootWindow.Refresh();
        }
    }

    public UIElementCollection(IElementContainer owner) => _owner = owner;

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
    public void Add(UIElement element)
    {
        using var scope = EnterLockScope();
        if (!_filters.Add(element))
            return;
        _list.Add(element);
        element.Parent = _owner;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddRange(params UIElement[] elements)
    {
        int length = elements.Length;
        if (length <= 0)
            return;

        using var scope = EnterLockScope();
        IElementContainer owner = _owner;
        HashSet<UIElement> filters = _filters;
        List<UIElement> list = _list;
        ref readonly UIElement elementsRef = ref UnsafeHelper.GetArrayDataReference(elements);

        bool anyAdded = false;
        int i = 0;
        do
        {
            UIElement element = UnsafeHelper.AddTypedOffsetAsReadOnly(in elementsRef, i);
            if (!filters.Add(element))
                continue;
            list.Add(element);
            element.Parent = owner;
            anyAdded = true;
        } while (++i < length);

        if (anyAdded)
            Changed?.Invoke(this, EventArgs.Empty);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddRange<TElements>(TElements elements) where TElements : IEnumerable<UIElement>
    {
        IElementContainer owner = _owner;

        using ArrayPool<UIElement>.RentScope rentScope = ArrayPool<UIElement>.Shared.EnterRentScopeAndCapture(elements);

        using var scope = EnterLockScope();
        HashSet<UIElement> filters = _filters;
        List<UIElement> list = _list;
        bool anyAdded = false;
        foreach (UIElement element in rentScope)
        {
            if (!filters.Add(element))
                continue;
            list.Add(element);
            element.Parent = owner;
            anyAdded = true;
        }

        if (anyAdded)
            Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        using var scope = EnterLockScope();
        _filters.Clear();

        List<UIElement> list = _list;
        bool anyRemoved = list.Count > 0;
        try
        {
            CoreWindow window = _owner.RootWindow;
            foreach (UIElement element in list)
                element.Parent = window;
        }
        finally
        {
            list.Clear();
        }
        if (anyRemoved)
            Changed?.Invoke(this, EventArgs.Empty);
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
        if (!_filters.Remove(element))
            return false;
        bool check = _list.Remove(element);
        DebugHelper.ThrowUnless(check);
        element.Parent = _owner.RootWindow;

        Changed?.Invoke(this, EventArgs.Empty);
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

    ~UIElementCollection() => DisposeCore(disposing: false);

    public void Dispose()
    {
        DisposeCore(disposing: true);
        GC.SuppressFinalize(this);
    }
}
