using System;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yggdrasill.Message
{
    public class UniMessageUIButton : UIBehaviour, IUniMessageIO
    {
        #region Inspector

        [Header(nameof(UniMessageUIButton))]
        [SerializeField]
        private Button m_Button = default;

        public Button Button => m_Button;

        [SerializeField]
        private Text m_Text = default;

        public Text Text => m_Text;

        #endregion Inspector

        private string m_MessageName = default;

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

        private IObservable<TData> RegisterAsSender<TData>(TData value)
        {
            m_Button.OnClickAsObservable().Subscribe(x => MessageCache.SendMessage(m_MessageName, value)).AddTo(m_Handler.Disposer);

            return MessageCache.GetObservable<TData>(m_MessageName);
        }

        private IObserver<TData> RegisterAsReceiver<TData>(TData value)
        {
            m_Text.text = value.ToString();
            MessageCache.GetObservable<TData>(m_MessageName).SubscribeToText(m_Text).AddTo(m_Handler.Disposer);

            return MessageCache.GetObserver<TData>(m_MessageName);
        }

        public IObservable<TData> RegisterAsSender<TData>(string name, TData value)
        {
            m_MessageName = name;
            m_Button.interactable = true;

            m_Handler.Reset();

            return RegisterAsSender(value);
        }

        public IObserver<TData> RegisterAsReceiver<TData>(string name, TData value)
        {
            m_MessageName = name;
            m_Button.interactable = false;

            m_Handler.Reset();

            return RegisterAsReceiver(value);
        }

        public (IObservable<TData>, IObserver<TData>) RegisterAsIO<TData>(string name, TData value)
        {
            m_MessageName = name;
            m_Button.interactable = true;
            
            m_Handler.Reset();

            return (RegisterAsSender(value), RegisterAsReceiver(value));
        }
    }
}