using System;

namespace SDKTools
{
    public class EventBus<TData> : IEventBus<TData>
    {
        public event Action<TData> Actions;

        public IDisposable Read(Action<TData> action)
        {
            Actions += action;

            return ValueDisposable.Create(action, x => Actions -= x);
        }

        public void Write(TData data)
        {
            Actions?.Invoke(data);
        }
    }

    public class EventBusBuffered<TData> : IEventBus<TData>
    {
        public static implicit operator TData(EventBusBuffered<TData> property) => property.Value;

        private TData m_Value;
        public TData Value => m_Value;

        private bool m_InvokeOnRead;

        public event Action<TData> Actions;

        public EventBusBuffered(TData initialValue, bool invokeOnRead = false)
        {
            m_Value = initialValue;
            m_InvokeOnRead = invokeOnRead;
        }

        public IDisposable Read(Action<TData> action)
        {
            if (action == null) { throw new ArgumentNullException(); }

            if (m_InvokeOnRead)
            {
                action.Invoke(m_Value);
            }

            Actions += action;

            return ValueDisposable.Create(action, x => Actions -= x);
        }

        public void Write(TData data)
        {
            m_Value = data;
            Actions?.Invoke(data);
        }
    }
}