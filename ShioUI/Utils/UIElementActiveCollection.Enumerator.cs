using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

using RiceTea.Core;

namespace ShioUI.Utils;

partial class UIElementActiveCollection
{
    public struct Enumerator : IEnumerator<UIElement>
    {
        private readonly UIElementActiveCollection _owner;

        private List<UIElement>.Enumerator _enumerator;
        private UIElement? _current;

        public Enumerator(UIElementActiveCollection owner)
        {
            _owner = owner;

            using (owner.EnterLockScope())
                _enumerator = owner._list.GetEnumerator();
        }

        public readonly UIElement Current
            => Atomics.Read(in _current) ?? InvalidOperationException.Throw<UIElement>("Enumeration has either not started or has already finished.");

        readonly object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            using Lock.Scope scope = _owner.EnterLockScope();

            ref List<UIElement>.Enumerator enumerator = ref _enumerator;
            if (enumerator.MoveNext())
            {
                Atomics.Write(ref _current, enumerator.Current);
                return true;
            }

            Atomics.Write(ref _current, null);
            return false;
        }

        public void Reset()
        {
            using Lock.Scope scope = _owner.EnterLockScope();

            ((IEnumerator<UIElement>)_enumerator).Reset();
            Atomics.Write(ref _current, null);
        }

        public void Dispose()
        {
            using Lock.Scope scope = _owner.EnterLockScope();

            _enumerator.Dispose();
            Atomics.Write(ref _current, null);
        }
    }
}
