using System;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SDKTools.Message
{
    public class UniMessageAdapterUIButton : UIBehaviour, IUniMessageIO
    {
        #region Inspector

        [Header(nameof(UniMessageAdapterUIButton))]
        [SerializeField]
        private Button m_Button = default;

        public Button Button => m_Button;

        [SerializeField]
        private Text m_Text = default;

        public Text Text => m_Text;

        #endregion Inspector

        private readonly DisposableHandler m_Handler = new DisposableHandler();

#if UNITY_EDITOR

        protected override void OnValidate()
        {
            base.OnValidate();

            if (m_Button == null)
            {
                m_Button = GetComponent<Button>();
            }
        }

#endif

        protected override void OnDestroy()
        {
            m_Handler.DisposeAll();
        }

        private IObservable<TData> RegisterAsSenderInternal<TData>(string name, TData value)
        {
            m_Button.OnClickAsObservable().Subscribe(x => MessageCache.SendMessage(name, value)).AddTo(m_Handler.Disposer);

            return MessageCache.GetObservable<TData>(name);
        }

        private IObserver<TData> RegisterAsReceiverInternal<TData>(string name, TData value)
        {
            m_Text.text = value.ToString();
            MessageCache.GetObservable<TData>(name).SubscribeToText(m_Text).AddTo(m_Handler.Disposer);

            return MessageCache.GetObserver<TData>(name);
        }

        public IObservable<TData> RegisterAsSender<TData>(string name, TData value)
        {
            m_Button.interactable = true;

            m_Handler.Reset();

            return RegisterAsSenderInternal(name, value);
        }

        public IObserver<TData> RegisterAsReceiver<TData>(string name, TData value)
        {
            m_Button.interactable = false;

            m_Handler.Reset();

            return RegisterAsReceiverInternal(name, value);
        }

        public (IObservable<TData>, IObserver<TData>) RegisterAsIO<TData>(string name, TData value)
        {
            m_Button.interactable = true;
            
            m_Handler.Reset();

            return (RegisterAsSenderInternal(name, value), RegisterAsReceiverInternal(name, value));
        }
    }
}