using System;
using UniRx;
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

        public IObserver<TData> RegisterAsReceiver<TData>(string name, TData value)
        {
            DisposableHelper.DisposeAndNull(ref m_MessageStream);

            m_Text.text = value.ToString();
            m_MessageStream = MessageCache.GetObservable<TData>(name).SubscribeToText(m_Text).AddTo(m_Text);

            return MessageCache.GetObserver<TData>(name);
        }
    }
}