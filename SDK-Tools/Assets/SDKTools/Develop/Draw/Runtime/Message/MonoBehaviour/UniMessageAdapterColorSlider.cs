using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SDKTools.Message
{
    public class UniMessageAdapterColorSlider : UIBehaviour, IUniMessageSender
    {
        #region Inspector

        [Header(nameof(UniMessageAdapterUISlider))]
        [SerializeField]
        private Slider m_SliderH = default;

        public Slider SliderH => m_SliderH;

        [SerializeField]
        private Slider m_SliderS = default;

        public Slider SliderS => m_SliderS;

        [SerializeField]
        private Slider m_SliderV = default;

        public Slider SliderV => m_SliderV;

        [SerializeField]
        private Image m_ColorOutput = default;

        public Image ColorOutput => m_ColorOutput;

        #endregion Inspector

        private readonly DisposableHandler m_Handler = new DisposableHandler();

        protected override void OnDestroy()
        {
            m_Handler.DisposeAll();
        }

        public IEventReader<TData> RegisterAsSenderInternal<TData>(string name, TData data)
        {
            m_Handler.Reset();

            switch (data)
            {
                case Color c:
                    Color.RGBToHSV(c, out var h, out var s, out var v);
                    m_SliderH.value = h;
                    m_SliderS.value = s;
                    m_SliderV.value = v;
                    SliderH.onValueChanged.AddListener(_ => SendColor(name));
                    SliderS.onValueChanged.AddListener(_ => SendColor(name));
                    SliderV.onValueChanged.AddListener(_ => SendColor(name));
                    break;

                default:
                    throw new InvalidCastException($"Cast was failed! {typeof(TData).Name}");
            }

            return MessageCache.GetEventReader<TData>(name);
        }

        private void SendColor(string name)
        {
            var color = Color.HSVToRGB(m_SliderH.value, m_SliderS.value, m_SliderV.value);

            m_ColorOutput.color = color;

            if (!string.IsNullOrEmpty(name))
            {
                MessageCache.SendMessage(name, color);
            }
        }

        private IEventWriter<TData> RegisterAsReceiverInternal<TData>(string name, TData data)
        {
            m_Handler.Reset();

            switch (data)
            {
                case Color c:
                    m_ColorOutput.color = c;
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<Color>(name).Read(x => m_ColorOutput.color = x));
                    break;

                default:
                    throw new InvalidCastException($"Cast was failed! {typeof(TData).Name}");
            }

            return MessageCache.GetEventWriter<TData>(name);
        }

        public IEventReader<TData> RegisterAsSender<TData>(string name, TData data)
        {
            m_SliderH.interactable = true;
            m_SliderS.interactable = true;
            m_SliderV.interactable = true;

            m_SliderH.onValueChanged.RemoveAllListeners();
            m_SliderS.onValueChanged.RemoveAllListeners();
            m_SliderV.onValueChanged.RemoveAllListeners();

            return RegisterAsSenderInternal(name, data);
        }

        public IEventWriter<TData> RegisterAsReceiver<TData>(string name, TData data)
        {
            m_SliderH.interactable = false;
            m_SliderS.interactable = false;
            m_SliderV.interactable = false;

            m_SliderH.onValueChanged.RemoveAllListeners();
            m_SliderS.onValueChanged.RemoveAllListeners();
            m_SliderV.onValueChanged.RemoveAllListeners();

            return RegisterAsReceiverInternal(name, data);
        }

        public (IEventReader<TData>, IEventWriter<TData>) RegisterAsIO<TData>(string name, TData data)
        {
            m_SliderH.interactable = true;
            m_SliderS.interactable = true;
            m_SliderV.interactable = true;

            m_SliderH.onValueChanged.RemoveAllListeners();
            m_SliderS.onValueChanged.RemoveAllListeners();
            m_SliderV.onValueChanged.RemoveAllListeners();

            return (RegisterAsSenderInternal(name, data), RegisterAsReceiverInternal(name, data));
        }
    }
}
