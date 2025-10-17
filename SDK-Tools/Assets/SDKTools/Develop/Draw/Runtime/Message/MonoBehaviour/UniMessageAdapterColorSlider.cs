using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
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

        private string m_MessageName = default;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

        protected override void OnDestroy()
        {
            m_Handler.DisposeAll();
        }

        public IObservable<TData> RegisterAsSender<TData>(TData value)
        {
            m_Handler.Reset();

            switch (value)
            {
                case Color c:
                    Color.RGBToHSV(c, out var h, out var s, out var v);
                    m_SliderH.value = h;
                    m_SliderS.value = s;
                    m_SliderV.value = v;
                    SliderH.OnValueChangedAsObservable().Subscribe(_ => SendColor()).AddTo(m_Handler.Disposer);
                    SliderS.OnValueChangedAsObservable().Subscribe(_ => SendColor()).AddTo(m_Handler.Disposer);
                    SliderV.OnValueChangedAsObservable().Subscribe(_ => SendColor()).AddTo(m_Handler.Disposer);
                    break;

                default:
                    throw new InvalidCastException($"Cast was failed! {typeof(TData).Name}");
            }

            return MessageCache.GetObservable<TData>(m_MessageName);
        }

        private void SendColor()
        {
            var color = Color.HSVToRGB(m_SliderH.value, m_SliderS.value, m_SliderV.value);

            m_ColorOutput.color = color;

            if (!string.IsNullOrEmpty(m_MessageName))
            {
                MessageCache.SendMessage(m_MessageName, color);
            }
        }

        private IObserver<TData> RegisterAsReceiver<TData>(TData value)
        {
            m_Handler.Reset();

            switch (value)
            {
                case Color c:
                    m_ColorOutput.color = c;
                    MessageCache.GetObservable<Color>(m_MessageName).Subscribe(x => m_ColorOutput.color = x).AddTo(m_Handler.Disposer);
                    break;

                default:
                    throw new InvalidCastException($"Cast was failed! {typeof(TData).Name}");
            }

            return MessageCache.GetObserver<TData>(m_MessageName);
        }

        public IObservable<TData> RegisterAsSender<TData>(string name, TData value)
        {
            m_MessageName = name;

            m_SliderH.interactable = true;
            m_SliderS.interactable = true;
            m_SliderV.interactable = true;

            return RegisterAsSender(value);
        }

        public IObserver<TData> RegisterAsReceiver<TData>(string name, TData value)
        {
            m_MessageName = name;

            m_SliderH.interactable = false;
            m_SliderS.interactable = false;
            m_SliderV.interactable = false;

            return RegisterAsReceiver(value);
        }

        public (IObservable<TData>, IObserver<TData>) RegisterAsIO<TData>(string name, TData value)
        {
            m_MessageName = name;

            m_SliderH.interactable = true;
            m_SliderS.interactable = true;
            m_SliderV.interactable = true;

            return (RegisterAsSender(value), RegisterAsReceiver(value));
        }
    }
}
