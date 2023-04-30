using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Yggdrasill.Develop
{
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
}
