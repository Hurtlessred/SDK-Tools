using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill.Develop
{
    public struct ResultIO<TData> : IObservable<TData>
    {
        public IUniConsoleItem Item { get; }

        private IObservable<TData> m_Observable;
        private IObserver<TData> m_Observer;

        public ResultIO(IUniConsoleItem item, IObservable<TData> observable, IObserver<TData> observer)
        {
            Item = item;

            m_Observable = observable;
            m_Observer = observer;
        }

        public IDisposable Subscribe(IObserver<TData> observer)
        {
            return m_Observable.Subscribe(observer);
        }

        public void Send(TData data)
        {
            m_Observer.OnNext(data);
        }
    }
}