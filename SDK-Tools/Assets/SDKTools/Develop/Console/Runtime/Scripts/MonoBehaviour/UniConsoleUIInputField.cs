using System;
using UnityEngine;
using SDKTools.Message;

namespace SDKTools.Develop
{
    public class UniConsoleUIInputField : UniConsoleItemBase, IUniConsoleItem
    {
        #region Inspector

        [Header(nameof(UniConsoleUIInputField))]
        [SerializeField]
        private UniConsoleScrollItemCommon m_Common = default;

        [SerializeField]
        private UniMessageAdapterUIInputFieldBase m_UIInputField = default;

        #endregion Inspector

#if UNITY_EDITOR

        protected virtual void OnValidate()
        {
            if (m_Common == null)
            {
                m_Common = GetComponentInChildren<UniConsoleScrollItemCommon>();
            }

            if (m_UIInputField == null)
            {
                m_UIInputField = GetComponentInChildren<UniMessageAdapterUIInputFieldBase>();
            }
        }

#endif

        public IObservable<TData> InitializeAsInput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UIInputField.RegisterAsSender(name, value);
        }

        public IObservable<TData> InitializeAsInput<TData>(string name, TData value, UniConsoleCustoms.IInputField custom)
        {
            return InitializeAsInput(name, value);
        }

        public IObserver<TData> InitializeAsOutput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UIInputField.RegisterAsReceiver(name, value);
        }

        public IObserver<TData> InitializeAsOutput<TData>(string name, TData value, UniConsoleCustoms.IInputField custom)
        {
            return InitializeAsOutput(name, value);
        }

        public (IObservable<TData>, IObserver<TData>) InitializeAsIO<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UIInputField.RegisterAsIO(name, value);
        }

        public (IObservable<TData>, IObserver<TData>) InitializeAsIO<TData>(string name, TData value, UniConsoleCustoms.IInputField custom)
        {
            return InitializeAsIO(name, value);
        }
    }
}