using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

using RiceTea.Core.Buffers;
using RiceTea.Core.Threading;

namespace ShioUI.Utils;

partial class UIElementActiveCollection
{
    public sealed partial class ActiveElementsView : IReadOnlyCollection<UIElement>, ILockableEnumerable<UIElement>
    {
        public event EventHandler? Changed;

        private readonly UIElementActiveCollection _owner;

        public UIElementActiveCollection Owner => _owner;

        public int Count
        {
            get
            {
                UIElementActiveCollection owner = _owner;
                Dictionary<UIElement, bool> filters = owner._filters;

                using Lock.Scope scope = owner.EnterLockScope();
                int i = 0;
                foreach (KeyValuePair<UIElement, bool> pair in filters)
                {
                    if (pair.Value)
                        i++;
                }
                return i;
            }
        }

        public ActiveElementsView(UIElementActiveCollection owner) => _owner = owner;

        public Lock.Scope EnterLockScope() => _owner.EnterLockScope();

        internal void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);

        public bool Contains(UIElement item)
        {
            UIElementActiveCollection owner = _owner;
            Dictionary<UIElement, bool> filters = owner._filters;
            using Lock.Scope scope = owner.EnterLockScope();

            return filters.TryGetValue(item, out bool active) && active;
        }

        public void CopyTo(UIElement[] array, int arrayIndex)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(arrayIndex, 0);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(arrayIndex, array.Length);

            UIElementActiveCollection owner = _owner;
            Dictionary<UIElement, bool> filters = owner._filters;

            using Lock.Scope scope = owner.EnterLockScope();

            int i = arrayIndex, length = array.Length;
            foreach (KeyValuePair<UIElement, bool> pair in filters)
            {
                if (pair.Value)
                {
                    array[i] = pair.Key;
                    if (++i >= length)
                        return;
                }
            }
        }

        public Enumerator GetEnumerator() => new Enumerator(this);

        IEnumerator<UIElement> ILockableEnumerable<UIElement>.GetEnumeratorWithoutLock() => new EnumeratorNoLock(this);

        IEnumerator<UIElement> IEnumerable<UIElement>.GetEnumerator() => GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
