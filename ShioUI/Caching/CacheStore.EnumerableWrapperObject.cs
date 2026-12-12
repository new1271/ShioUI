using System.Collections;
using System.Collections.Generic;

using RiceTea.Core.Buffers;
using RiceTea.Core.Extensions;

namespace ShioUI.Caching;

partial class CacheStore
{
    private sealed class EnumerableWrapperObject<T, TEnumerable> where T : class where TEnumerable : IEnumerable<T>
    {
        private readonly ArrayPool<T> _pool;
        private readonly TEnumerable _enumerable;

        public EnumerableWrapperObject(TEnumerable enumerable) : this(ArrayPool<T>.Shared, enumerable) { }

        public EnumerableWrapperObject(ArrayPool<T> pool, TEnumerable enumerable)
        {
            _pool = pool;
            _enumerable = enumerable;
        }

        public static CacheStore<T>.Body CreateCacheBody(object? obj)
        {
            EnumerableWrapperObject<T, TEnumerable> _this = (EnumerableWrapperObject<T, TEnumerable>)obj!;
            return new(_this._pool.EnterRentScopeAndCapture(_this._enumerable));
        }

        public static void DestroyCacheBody(object? obj, in CacheStore<T>.Body body)
        {
            EnumerableWrapperObject<T, TEnumerable> _this = (EnumerableWrapperObject<T, TEnumerable>)obj!;
            _this._pool.Return(body.Array);
        }
    }
}
