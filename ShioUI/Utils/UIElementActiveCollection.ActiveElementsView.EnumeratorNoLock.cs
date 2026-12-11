using System;
using System.Collections;
using System.Collections.Generic;

namespace ShioUI.Utils;

partial class UIElementActiveCollection
{
    partial class ActiveElementsView
    {
        private sealed class EnumeratorNoLock : IEnumerator<UIElement>
        {
            private readonly UIElementActiveCollection _owner;
            private readonly List<UIElement>.Enumerator _enumerator;

            private UIElement? _current;

            public EnumeratorNoLock(ActiveElementsView collection)
            {
                _owner = collection._owner;
                _enumerator = collection._owner._list.GetEnumerator();
            }

            public UIElement Current
                => _current ?? InvalidOperationException.Throw<UIElement>("Enumeration has either not started or has already finished.");

            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                Dictionary<UIElement, bool> filters = _owner._filters;
                List<UIElement>.Enumerator enumerator = _enumerator;
                while (enumerator.MoveNext())
                {
                    UIElement current = enumerator.Current;
                    if (filters.TryGetValue(current, out bool active) && active)
                    {
                        _current = enumerator.Current;
                        return true;
                    }
                }

                _current = null;
                return false;
            }

            public void Reset()
            {
                ((IDisposable)_enumerator).Dispose();
                _current = null;
            }

            public void Dispose()
            {
                _enumerator.Dispose();
                _current = null;
            }
        }
    }
}
