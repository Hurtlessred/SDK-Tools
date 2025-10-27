using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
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

        private IEventReader<TData> RegisterAsSenderInternal<TData>(string name, TData data)
        {
            UnityAction<float> send;

            switch (data)
            {
                case float f:
                    m_Slider.value = f;
                    send = x => MessageCache.SendMessage(name, x);
                    break;

                case int i:
                    m_Slider.value = i;
                    send = x => MessageCache.SendMessage(name, (int)x);
                    break;

                case bool b:
                    if (b) { m_Slider.value = m_Slider.maxValue; }
                    else { m_Slider.value = m_Slider.minValue; }

                    send = x => MessageCache.SendMessage(name, x > Center);
                    break;

                case string s:
                    m_Slider.value = float.Parse(s);
                    send = x => MessageCache.SendMessage(name, x.ToString());
                    break;

                case Unit u:
                    send = x => MessageCache.SendMessage(name, SDKTools.Unit.Default);
                    break;

                default:
                    throw new InvalidCastException($"Cast was failed! string to {typeof(TData).Name}");
            }

            m_Slider.onValueChanged.AddListener(send);

            return MessageCache.GetEventReader<TData>(name);
        }

        private IEventWriter<TData> RegisterAsReceiverInternal<TData>(string name, TData data)
        {
            switch (data)
            {
                case float v:
                    m_Slider.value = v;
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<float>(name).Read(x => m_Slider.value = x));
                    break;

                case int v:
                    m_Slider.value = v;
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<int>(name).Read(x => m_Slider.value = x));
                    break;

                case bool v:
                    ImportBool(v);
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<bool>(name).Read(x => ImportBool(x)));
                    break;

                case string v:
                    ImportString(v);
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<string>(name).Read(x => ImportString(x)));
                    break;

                default:
                    ImportDefault(data);
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<TData>(name).Read(x => ImportDefault(x)));
                    break;
            }

            return MessageCache.GetEventWriter<TData>(name);
        }

        private void ImportBool(bool data)
        {
            if (data)
            {
                m_Slider.value = m_Slider.maxValue;
            }
            else
            {
                m_Slider.value = m_Slider.minValue;
            }
        }

        private void ImportString(string data)
        {
            if (float.TryParse(data, out float f))
            {
                m_Slider.value = f;
            }
            else
            {
                m_Handler.DisposeAll();
                Debug.LogWarning($"Parse was failed! {data}");
            }
        }

        private void ImportDefault<TData>(TData data)
        {
            switch (data)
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

        public IEventReader<TData> RegisterAsSender<TData>(string name, TData data)
        {
            m_Slider.interactable = true;

            m_Handler.Reset();
            m_Slider.onValueChanged.RemoveAllListeners();

            return RegisterAsSenderInternal(name, data);
        }

        public IEventWriter<TData> RegisterAsReceiver<TData>(string name, TData data)
        {
            m_Slider.interactable = false;

            m_Handler.Reset();
            m_Slider.onValueChanged.RemoveAllListeners();

            return RegisterAsReceiverInternal(name, data);
        }

        public (IEventReader<TData>, IEventWriter<TData>) RegisterAsIO<TData>(string name, TData data)
        {
            m_Slider.interactable = true;

            m_Handler.Reset();
            m_Slider.onValueChanged.RemoveAllListeners();

            return (RegisterAsSenderInternal(name, data), RegisterAsReceiverInternal(name, data));
        }
    }
}