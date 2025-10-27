using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace SDKTools.Message
{
    public class UniMessageAdapterUIInputFieldUGUI : UniMessageAdapterUIInputFieldBase
    {
        #region Inspector

        [SerializeField]
        private InputField m_InputField = default;

        public InputField InputField => m_InputField;

        #endregion Inspector

        private readonly DisposableHandler m_Handler = new DisposableHandler();

#if UNITY_EDITOR

        protected override void OnValidate()
        {
            base.OnValidate();

            if (m_InputField == null)
            {
                m_InputField = GetComponent<InputField>();
            }
        }

#endif

        protected override void OnDestroy()
        {
            m_Handler.DisposeAll();
        }

        private IEventReader<TData> RegisterAsSenderInternal<TData>(string name, TData data)
        {
            UnityAction<string> send;

            switch (data)
            {
                case string s:
                    m_InputField.text = s;
                    send = x => MessageCache.SendMessage(name, x);
                    break;

                case float f:
                    m_InputField.text = f.ToString();
                    send = x =>
                    {
                        if (float.TryParse(x, out var result))
                        {
                            MessageCache.SendMessage(name, result);
                        }
                    };
                    break;

                case int i:
                    m_InputField.text = i.ToString();
                    send = x =>
                    {
                        if (int.TryParse(x, out var result))
                        {
                            MessageCache.SendMessage(name, result);
                        }
                    };
                    break;

                case byte b:
                    m_InputField.text = b.ToString();
                    send = x =>
                    {
                        if (byte.TryParse(x, out var result))
                        {
                            MessageCache.SendMessage(name, result);
                        }
                    };
                    break;

                case bool b:
                    m_InputField.text = b.ToString();
                    send = x =>
                    {
                        if (bool.TryParse(x, out var result))
                        {
                            MessageCache.SendMessage(name, result);
                        }
                    };
                    break;

                case Unit u:
                    m_InputField.text = u.ToString();
                    send = x =>
                    {
                        MessageCache.SendMessage(name, SDKTools.Unit.Default);
                    };
                    break;

                default:
                    throw new InvalidCastException($"Cast was failed! string to {typeof(TData).Name}");
            }

            m_InputField.onValueChanged.AddListener(send);

            return MessageCache.GetEventReader<TData>(name);
        }

        private IEventWriter<TData> RegisterAsReceiverInternal<TData>(string name, TData data)
        {
            switch (data)
            {
                case string v:
                    m_InputField.text = v;
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<string>(name).Read(x => m_InputField.text = x));
                    break;

                default:
                    m_InputField.text = data.ToString();
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<TData>(name).Read(x => m_InputField.text = x.ToString()));
                    break;
            }

            return MessageCache.GetEventWriter<TData>(name);
        }

        public override IEventReader<TData> RegisterAsSender<TData>(string name, TData data)
        {
            m_InputField.interactable = true;

            m_Handler.Reset();
            m_InputField.onValueChanged.RemoveAllListeners();

            return RegisterAsSenderInternal(name, data);
        }

        public override IEventWriter<TData> RegisterAsReceiver<TData>(string name, TData data)
        {
            m_InputField.interactable = false;

            m_Handler.Reset();
            m_InputField.onValueChanged.RemoveAllListeners();

            return RegisterAsReceiverInternal(name, data);
        }

        public override (IEventReader<TData>, IEventWriter<TData>) RegisterAsIO<TData>(string name, TData data)
        {
            m_InputField.interactable = true;

            m_Handler.Reset();
            m_InputField.onValueChanged.RemoveAllListeners();

            return (RegisterAsSenderInternal(name, data), RegisterAsReceiverInternal(name, data));
        }
    }
}