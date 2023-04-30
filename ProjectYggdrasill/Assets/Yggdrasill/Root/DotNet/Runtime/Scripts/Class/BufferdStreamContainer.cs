using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;

namespace Yggdrasill
{
    public class BufferdStreamContainer<TOwner>
    {
        private static class BufferHolder<T>
        {
            public static ReactiveProperty<T> Buffer { get; } = new ReactiveProperty<T>();
        }

        public IObservable<T> GetStream<T>()
        {
            return BufferHolder<T>.Buffer;
        }

        public bool HasData<T>()
        {
            return BufferHolder<T>.Buffer.HasValue;
        }

        public T GetData<T>()
        {
            return BufferHolder<T>.Buffer.Value;
        }

        public void SetData<T>(T data)
        {
            BufferHolder<T>.Buffer.Value = data;
        }
    }
}
