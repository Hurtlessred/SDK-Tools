using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SDKTools.Message
{
    public class UniMessageAdapterUIText : UIBehaviour, IUniMessageReceiver
    {
        #region Inspector

        [Header(nameof(UniMessageAdapterUIText))]
        [SerializeField]
        private Text m_Text = default;

        #endregion Inspector

        private IDisposable m_MessageStream = default;

#if UNITY_EDITOR

        protected override void OnValidate()
        {
            base.OnValidate();

            if (m_Text == null)
            {
                m_Text = GetComponent<Text>();
            }
        }

#endif

        private void MessageToText<TData>(TData data)
        {
            m_Text.text = data.ToString();
        }

        public IEventWriter<TData> RegisterAsReceiver<TData>(string name, TData data)
        {
            DisposableHelper.DisposeAndNull(ref m_MessageStream);

            MessageToText(data);

            m_MessageStream = MessageCache.GetEventReader<TData>(name).Read(MessageToText);

            return MessageCache.GetEventWriter<TData>(name);
        }
    }
}