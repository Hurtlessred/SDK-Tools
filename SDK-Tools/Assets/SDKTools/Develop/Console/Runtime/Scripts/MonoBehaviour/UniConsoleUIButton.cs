using System;
using UnityEngine;
using SDKTools.Message;

namespace SDKTools.Develop
{
    public class UniConsoleUIButton : UniConsoleItemBase, IUniConsoleItem
    {
        #region Inspector

        [Header(nameof(UniConsoleUIButton))]
        [SerializeField]
        private UniConsoleScrollItemCommon m_Common = default;

        [SerializeField]
        private UniMessageAdapterUIButton m_UIButton = default;

        #endregion Inspector

#if UNITY_EDITOR

        protected virtual void OnValidate()
        {
            if (m_Common == null)
            {
                m_Common = GetComponentInChildren<UniConsoleScrollItemCommon>();
            }

            if (m_UIButton == null)
            {
                m_UIButton = GetComponentInChildren<UniMessageAdapterUIButton>();
            }
        }

#endif

        public IEventReader<TData> InitializeAsInput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UIButton.RegisterAsSender(name, value);
        }

        public IEventReader<TData> InitializeAsInput<TData>(string name, TData value, UniConsoleCustoms.IButton custom)
        {
            return InitializeAsInput(name, value);
        }

        public IEventWriter<TData> InitializeAsOutput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UIButton.RegisterAsReceiver(name, value);
        }

        public IEventWriter<TData> InitializeAsOutput<TData>(string name, TData value, UniConsoleCustoms.IButton custom)
        {
            return InitializeAsOutput(name, value);
        }

        public (IEventReader<TData>, IEventWriter<TData>) InitializeAsIO<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UIButton.RegisterAsIO(name, value);
        }

        public (IEventReader<TData>, IEventWriter<TData>) InitializeAsIO<TData>(string name, TData value, UniConsoleCustoms.IButton custom)
        {
            return InitializeAsIO(name, value);
        }
    }
}