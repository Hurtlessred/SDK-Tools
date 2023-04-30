using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

namespace Yggdrasill.Message
{
    public class UniMessageAutoRegister : MonoBehaviour
    {
        public enum EBehaviourType
        {
            Sender,
            Receiver,
        }

        [Serializable]
        public class BehaviourTypeReactiveProperty : ReactiveProperty<EBehaviourType> { }

        private enum EValueType
        {
            String,
            Float,
            Int,
            Bool,
            Unit,
        }

        [Serializable]
        private class ValueTypeReactiveProperty : ReactiveProperty<EValueType> { }

#if UNITY_EDITOR

        [UnityEditor.CustomPropertyDrawer(typeof(BehaviourTypeReactiveProperty))]
        [UnityEditor.CustomPropertyDrawer(typeof(ValueTypeReactiveProperty))]
        private class ExtendInspectorDisplayDrawer : InspectorDisplayDrawer { }

#endif

        #region Inspector

        [Header(nameof(UniMessageAutoRegister))]
        [SerializeField]
        private StringReactiveProperty m_MessageNameProperty = new StringReactiveProperty();

        [SerializeField]
        private ValueTypeReactiveProperty m_ValueType = new ValueTypeReactiveProperty();

        [SerializeField]
        private BehaviourTypeReactiveProperty m_BehaviourType = new BehaviourTypeReactiveProperty();

        #endregion Inspector

        protected virtual void Start()
        {
            RegisterMessage();

            var list = new List<IObservable<Unit>>();

            list.Add(m_MessageNameProperty.Select(_ => Unit.Default));
            list.Add(m_ValueType.Select(_ => Unit.Default));
            list.Add(m_BehaviourType.Select(_ => Unit.Default));

            Observable
                .Merge(list)
                .Subscribe(_ => RegisterMessage());
        }

        private void RegisterMessage()
        {
            switch (m_BehaviourType.Value)
            {
                case EBehaviourType.Sender:
                    RegisterAsSender(m_ValueType.Value);
                    break;

                case EBehaviourType.Receiver:
                    RegisterAsReceiver(m_ValueType.Value);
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
                    sender.RegisterAsSender(m_MessageNameProperty.Value, string.Empty);
                    break;

                case EValueType.Float:
                    sender.RegisterAsSender(m_MessageNameProperty.Value, 0f);
                    break;

                case EValueType.Int:
                    sender.RegisterAsSender(m_MessageNameProperty.Value, 0);
                    break;

                case EValueType.Bool:
                    sender.RegisterAsSender(m_MessageNameProperty.Value, false);
                    break;

                case EValueType.Unit:
                    sender.RegisterAsSender(m_MessageNameProperty.Value, Unit.Default);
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
                    receiver.RegisterAsReceiver(m_MessageNameProperty.Value, string.Empty);
                    break;

                case EValueType.Float:
                    receiver.RegisterAsReceiver(m_MessageNameProperty.Value, 0f);
                    break;

                case EValueType.Int:
                    receiver.RegisterAsReceiver(m_MessageNameProperty.Value, 0);
                    break;

                case EValueType.Bool:
                    receiver.RegisterAsReceiver(m_MessageNameProperty.Value, false);
                    break;

                case EValueType.Unit:
                    receiver.RegisterAsReceiver(m_MessageNameProperty.Value, Unit.Default);
                    break;
            }
        }
    }
}