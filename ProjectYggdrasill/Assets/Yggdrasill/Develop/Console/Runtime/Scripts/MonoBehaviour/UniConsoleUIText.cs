using System;
using UnityEngine;
using Yggdrasill.Message;

namespace Yggdrasill.Develop
{
    public class UniConsoleUIText : UniConsoleItemBase, IUniConsoleItem
    {
        #region Inspector

        [Header(nameof(UniConsoleUIText))]
        [SerializeField]
        private UniConsoleScrollItemCommon m_Common = default;

        [SerializeField]
        private UniMessageUIText m_UIText = default;

        #endregion Inspector

#if UNITY_EDITOR

        protected virtual void OnValidate()
        {
            if (m_Common == null)
            {
                m_Common = GetComponentInChildren<UniConsoleScrollItemCommon>();
            }

            if (m_UIText == null)
            {
                m_UIText = GetComponentInChildren<UniMessageUIText>();
            }
        }

#endif

        public IObserver<TData> InitializeAsOutput<TData>(string name, TData data)
        {
            m_Common.Initialize(name, this);

            return m_UIText.RegisterAsReceiver(name, data);
        }

        public IObserver<TData> InitializeAsOutput<TData>(string name, TData data, UniConsoleCustoms.IText custom)
        {
            return InitializeAsOutput(name, data);
        }
    }
}