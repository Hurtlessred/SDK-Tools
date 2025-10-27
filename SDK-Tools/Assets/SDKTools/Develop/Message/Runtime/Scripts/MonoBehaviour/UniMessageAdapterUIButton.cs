using System;
using Unity.Plastic.Newtonsoft.Json.Linq;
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

		private void MessageToText<TData>(TData data)
		{
			m_Text.text = data.ToString();
		}

        private IEventReader<TData> RegisterAsSenderInternal<TData>(string name, TData data)
        {
            m_Button.onClick.AddListener(() => MessageCache.SendMessage(name, data));

            return MessageCache.GetEventReader<TData>(name);
        }

        private IEventWriter<TData> RegisterAsReceiverInternal<TData>(string name, TData data)
        {
			MessageToText(data);

			m_Handler.Disposer.Add(MessageCache.GetEventReader<TData>(name).Read(MessageToText));

            return MessageCache.GetEventWriter<TData>(name);
        }

		public IEventReader<TData> RegisterAsSender<TData>(string name, TData data)
        {
            m_Button.interactable = true;

            m_Handler.Reset();
            m_Button.onClick.RemoveAllListeners();

            return RegisterAsSenderInternal(name, data);
        }

        public IEventWriter<TData> RegisterAsReceiver<TData>(string name, TData data)
        {
            m_Button.interactable = false;

            m_Handler.Reset();
            m_Button.onClick.RemoveAllListeners();

            return RegisterAsReceiverInternal(name, data);
        }

        public (IEventReader<TData>, IEventWriter<TData>) RegisterAsIO<TData>(string name, TData value)
        {
            m_Button.interactable = true;

            m_Handler.Reset();
            m_Button.onClick.RemoveAllListeners();

            return (RegisterAsSenderInternal(name, value), RegisterAsReceiverInternal(name, value));
        }
    }
}