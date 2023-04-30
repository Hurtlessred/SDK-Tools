using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Yggdrasill.Develop
{
    public struct ResultInput<TData> : IObservable<TData>
    {
        private IObservable<TData> m_Observable;

        public IUniConsoleItem Item { get; }

        public ResultInput(IUniConsoleItem item, IObservable<TData> observable)
        {
            m_Observable = observable;
            Item = item;
        }

        public IDisposable Subscribe(IObserver<TData> observer)
        {
            return m_Observable.Subscribe(observer);
        }
    }
}
