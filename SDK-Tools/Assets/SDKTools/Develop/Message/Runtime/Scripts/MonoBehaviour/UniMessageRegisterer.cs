using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Message
{
    public class UniMessageRegisterer : MonoBehaviour
    {
        public enum EBehaviourType
        {
            Sender,
            Receiver,
        }

        private enum EValueType
        {
            String,
            Float,
            Int,
            Bool,
            Unit,
        }


        #region Inspector

        [Header(nameof(UniMessageRegisterer))]
        [SerializeField]
        private string m_MessageName;

        [SerializeField]
        private EValueType m_ValueType = EValueType.Unit;

        [SerializeField]
        private EBehaviourType m_BehaviourType = EBehaviourType.Receiver;

        #endregion Inspector

        protected virtual void Start()
        {
            RegisterMessage(m_BehaviourType, m_ValueType);
        }

        private void RegisterMessage(EBehaviourType eBehaviourType, EValueType eValueType)
        {
            switch (eBehaviourType)
            {
                case EBehaviourType.Sender:
                    RegisterAsSender(eValueType);
                    break;

                case EBehaviourType.Receiver:
                    RegisterAsReceiver(eValueType);
                    break;
            }
        }

        private void RegisterAsSender(EValueType eValueType)
        {
            var sender = GetComponent<IUniMessageSender>();

            if (sender == null)
            {
                Debug.LogWarning($"{nameof(IUniMessageSender)} not found.", this);
                return;
            }

            switch (eValueType)
            {
                case EValueType.String:
                    sender.RegisterAsSender(m_MessageName, string.Empty);
                    break;

                case EValueType.Float:
                    sender.RegisterAsSender(m_MessageName, 0f);
                    break;

                case EValueType.Int:
                    sender.RegisterAsSender(m_MessageName, 0);
                    break;

                case EValueType.Bool:
                    sender.RegisterAsSender(m_MessageName, false);
                    break;

                case EValueType.Unit:
                    sender.RegisterAsSender(m_MessageName, SDKTools.Unit.Default);
                    break;
            }
        }

        private void RegisterAsReceiver(EValueType eValueType)
        {
            var receiver = GetComponent<IUniMessageReceiver>();

            if (receiver == null)
            {
                Debug.LogWarning($"{nameof(IUniMessageReceiver)} not found.", this);
                return;
            }

            switch (eValueType)
            {
                case EValueType.String:
                    receiver.RegisterAsReceiver(m_MessageName, string.Empty);
                    break;

                case EValueType.Float:
                    receiver.RegisterAsReceiver(m_MessageName, 0f);
                    break;

                case EValueType.Int:
                    receiver.RegisterAsReceiver(m_MessageName, 0);
                    break;

                case EValueType.Bool:
                    receiver.RegisterAsReceiver(m_MessageName, false);
                    break;

                case EValueType.Unit:
                    receiver.RegisterAsReceiver(m_MessageName, SDKTools.Unit.Default);
                    break;
            }
        }
    }
}