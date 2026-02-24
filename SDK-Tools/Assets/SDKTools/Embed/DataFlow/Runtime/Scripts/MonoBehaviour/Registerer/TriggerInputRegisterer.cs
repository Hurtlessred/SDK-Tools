using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// trigger（Collider）とFlowInputを関連付けるregistererクラス
    /// </summary>
    public class TriggerInputRegisterer<TValue> : MonoBehaviour, IRegisterer, FlowManagerGetter<TValue>.IObserver
    {
        // IRegisterer
        /// <summary>registererの型を取得します</summary>
        public Type RegistererType => typeof(TriggerRegisterer<TValue>);

        // FlowManagerGetter<TValue>.IObserver
        void StaticHolder<IFlowManager<TValue>>.IObserver.InstanceRegistered(IFlowManager<TValue> instance)
        {
            RegisterCollider(instance);
        }

        void StaticHolder<IFlowManager<TValue>>.IObserver.InstanceUnregistered(IFlowManager<TValue> instance)
        {
            UnregisterCollider(instance);
        }

        // Member
        [Header(nameof(TriggerInputRegisterer<TValue>))]
        [SerializeField]
        private FlowInputBase<TValue> m_Input;

        [SerializeField]
        private Collider m_Collider;

        // Unity
        private void OnEnable()
        {
            FlowManagerGetter<TValue>.Observe(this);
        }

        private void OnDisable()
        {
            FlowManagerGetter<TValue>.Unobserve(this);
        }

        // Method
        private void RegisterCollider(IFlowManager<TValue> instance)
        {
            TriggerRegisterer<TValue>.RegisterInput(m_Collider, m_Input);
        }

        private void UnregisterCollider(IFlowManager<TValue> instance)
        {
            TriggerRegisterer<TValue>.UnregisterInput(m_Collider);
        }
    }
}