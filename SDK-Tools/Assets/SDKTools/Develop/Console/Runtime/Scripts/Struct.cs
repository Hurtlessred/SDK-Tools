using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Develop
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

    public struct ResultOutput<TData>
    {
        private IObserver<TData> m_Observer;

        public IUniConsoleItem Item { get; }

        public ResultOutput(IUniConsoleItem item, IObserver<TData> observer)
        {
            m_Observer = observer;
            Item = item;
        }

        public void Send(TData data)
        {
            m_Observer.OnNext(data);
        }
    }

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
