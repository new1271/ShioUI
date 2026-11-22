using System.Runtime.CompilerServices;

using RiceTea.Core.Buffers;

namespace ShioUI.Caching;

partial class CacheStore<T>
{
    public readonly record struct Body(T[] Array, int Count)
    {
        public Body(in ArrayPool<T>.RentScope scope) : this(Transform(scope, out int count), count) { }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static T[] Transform(in ArrayPool<T>.RentScope scope, out int count)
        {
            (T[] array, count) = scope;
            return array;
        }
    }
}
