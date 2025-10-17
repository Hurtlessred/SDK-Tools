using System;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SDKTools.Message
{
    public class UniMessageAdapterUISlider : UIBehaviour, IUniMessageIO
    {
        #region Inspector

        [Header(nameof(UniMessageAdapterUISlider))]
        [SerializeField]
        private Slider m_Slider = default;

        public Slider Slider => m_Slider;

        #endregion Inspector

        private float Center => (m_Slider.minValue + m_Slider.maxValue) / 2;

        private string m_MessageName = default;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

#if UNITY_EDITOR

        protected override void OnValidate()
        {
            base.OnValidate();

            if (m_Slider == null)
            {
                m_Slider = GetComponent<Slider>();
            }
        }

#endif

        protected override void OnDestroy()
        {
            m_Handler.DisposeAll();
        }

        private IObservable<TData> RegisterAsSender<TData>(TData value)
        {
            Action<float> send;

            switch (value)
            {
                case float f:
                    m_Slider.value = f;
                    send = x => MessageCache.SendMessage(m_MessageName, x);
                    break;

                case int i:
                    m_Slider.value = i;
                    send = x => MessageCache.SendMessage(m_MessageName, (int)x);
                    break;

                case bool b:
                    if (b) { m_Slider.value = m_Slider.maxValue; }
                    else { m_Slider.value = m_Slider.minValue; }

                    send = x => MessageCache.SendMessage(m_MessageName, x > Center);
                    break;

                case string s:
                    m_Slider.value = float.Parse(s);
                    send = x => MessageCache.SendMessage(m_MessageName, x.ToString());
                    break;

                case Unit u:
                    send = x => MessageCache.SendMessage(m_MessageName, Unit.Default);
                    break;

                default:
                    throw new InvalidCastException($"Cast was failed! string to {typeof(TData).Name}");
            }

            m_Slider.OnValueChangedAsObservable().Subscribe(send).AddTo(m_Handler.Disposer);

            return MessageCache.GetObservable<TData>(m_MessageName);
        }

        private IObserver<TData> RegisterAsReceiver<TData>(TData value)
        {
            switch (value)
            {
                case float v:
                    m_Slider.value = v;
                    MessageCache.GetObservable<float>(m_MessageName).Subscribe(x => m_Slider.value = x).AddTo(m_Handler.Disposer);
                    break;

                case int v:
                    m_Slider.value = v;
                    MessageCache.GetObservable<int>(m_MessageName).Subscribe(x => m_Slider.value = x).AddTo(m_Handler.Disposer);
                    break;

                case bool v:
                    ImportBool(v);
                    MessageCache.GetObservable<bool>(m_MessageName).Subscribe(x => ImportBool(x)).AddTo(m_Handler.Disposer);
                    break;

                case string v:
                    ImportString(v);
                    MessageCache.GetObservable<string>(m_MessageName).Subscribe(x => ImportString(x)).AddTo(m_Handler.Disposer);
                    break;

                default:
                    ImportDefault(value);
                    MessageCache.GetObservable<TData>(m_MessageName).Subscribe(x => ImportDefault(x)).AddTo(m_Handler.Disposer);
                    break;
            }

            return MessageCache.GetObserver<TData>(m_MessageName);
        }

        private void ImportBool(bool value)
        {
            if (value)
            {
                m_Slider.value = m_Slider.maxValue;
            }
            else
            {
                m_Slider.value = m_Slider.minValue;
            }
        }

        private void ImportString(string value)
        {
            if (float.TryParse(value, out float f))
            {
                m_Slider.value = f;
            }
            else
            {
                m_Handler.DisposeAll();
                Debug.LogWarning($"Parse was failed! {value}");
            }
        }

        private void ImportDefault<TData>(TData value)
        {
            switch (value)
            {
                case float f:
                    m_Slider.value = f;
                    break;

                default:
                    m_Handler.DisposeAll();
                    Debug.LogWarning($"Cast was failed! {typeof(TData).Name} to float");
                    break;
            }
        }

        public IObservable<TData> RegisterAsSender<TData>(string name, TData value)
        {
            m_MessageName = name;
            m_Slider.interactable = true;

            m_Handler.Reset();

            return RegisterAsSender(value);
        }

        public IObserver<TData> RegisterAsReceiver<TData>(string name, TData value)
        {
            m_MessageName = name;
            m_Slider.interactable = false;

            m_Handler.Reset();

            return RegisterAsReceiver(value);
        }

        public (IObservable<TData>, IObserver<TData>) RegisterAsIO<TData>(string name, TData value)
        {
            m_MessageName = name;
            m_Slider.interactable = true;

            m_Handler.Reset();

            return (RegisterAsSender(value), RegisterAsReceiver(value));
        }
    }
}