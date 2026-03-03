using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;

namespace CombinedCollider
{
    public static class ValueDisposable
    {
        public static Disposable<T> Create<T>(T state, Action<T> onDispose) => new(state, onDispose);

        public readonly struct Disposable<T> : IDisposable
        {
            private readonly T state;
            private readonly Action<T> onDispose;

            internal Disposable(T state, Action<T> onDispose)
            {
                this.state = state;
                this.onDispose = onDispose;
            }

            void IDisposable.Dispose()
            {
                onDispose?.Invoke(state);
            }
        }
    }

    public static class Utility
    {
        public static ValueDisposable.Disposable<T[]> RentCopyedArray<T>(ICollection<T> collection, out T[] array)
        {
            array = ArrayPool<T>.Shared.Rent(collection.Count);
            collection.CopyTo(array, 0);

            return ValueDisposable.Create(array, array => ArrayPool<T>.Shared.Return(array));
        }
    }
}
