using System;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SDKTools.Message
{
    public class UniMessageAdapterUIInputFieldTMP : UniMessageAdapterUIInputFieldBase
    {
        #region Inspector

        [SerializeField]
        private TMP_InputField m_InputField = default;

        public TMP_InputField InputField => m_InputField;

        #endregion Inspector

        private string m_MessageName = default;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

#if UNITY_EDITOR

        protected override void OnValidate()
        {
            base.OnValidate();

            if (m_InputField == null)
            {
                m_InputField = GetComponent<TMP_InputField>();
            }
        }

#endif

        protected override void OnDestroy()
        {
            m_Handler.DisposeAll();
        }

        private IObservable<TData> RegisterAsSender<TData>(TData value)
        {
            Action<string> send;

            switch (value)
            {
                case string s:
                    m_InputField.text = s;
                    send = x => MessageCache.SendMessage(m_MessageName, x);
                    break;

                case float f:
                    m_InputField.text = f.ToString();
                    send = x =>
                    {
                        if (float.TryParse(x, out var result))
                        {
                            MessageCache.SendMessage(m_MessageName, result);
                        }
                    };
                    break;

                case int i:
                    m_InputField.text = i.ToString();
                    send = x =>
                    {
                        if (int.TryParse(x, out var result))
                        {
                            MessageCache.SendMessage(m_MessageName, result);
                        }
                    };
                    break;

                case byte b:
                    m_InputField.text = b.ToString();
                    send = x =>
                    {
                        if (byte.TryParse(x, out var result))
                        {
                            MessageCache.SendMessage(m_MessageName, result);
                        }
                    };
                    break;

                case bool b:
                    m_InputField.text = b.ToString();
                    send = x =>
                    {
                        if (bool.TryParse(x, out var result))
                        {
                            MessageCache.SendMessage(m_MessageName, result);
                        }
                    };
                    break;

                case Unit u:
                    m_InputField.text = u.ToString();
                    send = x =>
                    {
                        MessageCache.SendMessage(m_MessageName, Unit.Default);
                    };
                    break;

                default:
                    throw new InvalidCastException($"Cast was failed! string to {typeof(TData).Name}");
            }

            m_InputField.onValueChanged.AsObservable().Subscribe(send).AddTo(m_Handler.Disposer);

            return MessageCache.GetObservable<TData>(m_MessageName);
        }

        private IObserver<TData> RegisterAsReceiver<TData>(TData value)
        {
            switch (value)
            {
                case string v:
                    m_InputField.text = v;
                    MessageCache.GetObservable<string>(m_MessageName).Subscribe(x => m_InputField.text = x).AddTo(m_Handler.Disposer);
                    break;

                default:
                    m_InputField.text = value.ToString();
                    MessageCache.GetObservable<TData>(m_MessageName).Subscribe(x => m_InputField.text = x.ToString()).AddTo(m_Handler.Disposer);
                    break;
            }

            return MessageCache.GetObserver<TData>(m_MessageName);
        }

        public override IObservable<TData> RegisterAsSender<TData>(string name, TData value)
        {
            m_MessageName = name;
            m_InputField.interactable = true;

            m_Handler.Reset();

            return RegisterAsSender(value);
        }

        public override IObserver<TData> RegisterAsReceiver<TData>(string name, TData value)
        {
            m_MessageName = name;
            m_InputField.interactable = false;

            m_Handler.Reset();

            return RegisterAsReceiver(value);
        }

        public override (IObservable<TData>, IObserver<TData>) RegisterAsIO<TData>(string name, TData value)
        {
            m_MessageName = name;
            m_InputField.interactable = true;

            m_Handler.Reset();

            return (RegisterAsSender(value), RegisterAsReceiver(value));
        }
    }
}