using System;
using UniRx;

namespace Yggdrasill
{
    public class QueuedStreamContainer<TOwner>
    {
        private static class QueueHolder<T>
        {
            public static ReplaySubject<T> Queue { get; } = new ReplaySubject<T>();
        }

        public IObservable<T> GetStream<T>()
        {
            return QueueHolder<T>.Queue;
        }

        public void SetData<T>(T data)
        {
            QueueHolder<T>.Queue.OnNext(data);
        }
    }
}