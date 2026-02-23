using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// DataInputのデフォルト実装クラス
    /// </summary>
    /// <typeparam name="TValue">ハプティクス値の型</typeparam>
    public abstract class FlowInputDefault<TValue> : FlowInputBase<TValue>, FlowManagerGetter<TValue>.IObserver
    {
        // IManagedRegistry<IDataSource<TValue>>
        /// <inheritdoc/>
        public override bool RequestRegister(IRegisterer registerer, IDataSource<TValue> source)
        {
            var registration = (registerer, source);

            if (m_HapticSourceRequestRegisterList.Contains(registration) || m_HapticSourceRegisteredList.Contains(registration)) { return false; }

            if (!source.OnRegistering(registerer, this))
            {
                Debug.LogWarning($"[{name}] {nameof(RequestRegister)} rejected at source", this);
                return false;
            }

            m_HapticSourceRequestRegisterList.Add(registration);
            return true;
        }

        /// <inheritdoc/>
        public override bool RequestUnregister(IRegisterer registerer, IDataSource<TValue> source)
        {
            var unregistration = (registerer, source);

            if (m_HapticSourceRequestUnregisterList.Contains(unregistration) || !m_HapticSourceRegisteredList.Contains(unregistration)) { return false; }

            if (!source.OnUnregistering(registerer, this))
            {
                Debug.LogWarning($"[{name}] {nameof(RequestUnregister)} rejected at source", this);
                return false;
            }

            m_HapticSourceRequestUnregisterList.Add(unregistration);
            return true;
        }

        // IManageableRegistry
        /// <inheritdoc/>
        public override void ApproveAllRegistrationRequests()
        {
            if (m_HapticSourceRequestRegisterList.Count == 0) { return; }

            for (int i = 0; i < m_HapticSourceRequestRegisterList.Count; i++)
            {
                var registration = m_HapticSourceRequestRegisterList[i];

                (var registerer, var source) = registration;

                m_HapticSourceRegisteredList.Add(registration);
                source.OnRegistered(registerer, this);
            }

            m_HapticSourceRequestRegisterList.Clear();

            RefreshSourceList();
        }

        /// <inheritdoc/>
        public override void RejectAllRegistrationRequests()
        {
            m_HapticSourceRequestRegisterList.Clear();

            Debug.LogWarning($"[{name}] {nameof(RequestRegister)} rejected at manager", this);
        }

        /// <inheritdoc/>
        public override void ApproveAllUnregistrationRequests()
        {
            if (m_HapticSourceRequestUnregisterList.Count == 0) { return; }

            for (int i = 0; i < m_HapticSourceRequestUnregisterList.Count; i++)
            {
                var unregistration = m_HapticSourceRequestUnregisterList[i];

                (var registerer, var source) = unregistration;

                m_HapticSourceRegisteredList.Remove(unregistration);
                source.OnUnregistered(registerer, this);
            }

            m_HapticSourceRequestUnregisterList.Clear();

            RefreshSourceList();
        }

        /// <inheritdoc/>
        public override void RejectAllUnregistrationRequests()
        {
            m_HapticSourceRequestUnregisterList.Clear();

            Debug.LogWarning($"[{name}] {nameof(RequestUnregister)} rejected at manager", this);
        }

        // IHapticInput<TValue>
        public override IReadOnlyList<IDataSource<TValue>> Sources => m_HapticSourceList;

        // HapticManagerGetter<TValue>.IObserver
        void StaticHolder<IFlowManager<TValue>>.IObserver.InstanceRegistered(IFlowManager<TValue> instance)
        {
            if (!instance.RequestRegister(this))
            {
                Debug.LogWarning($"[{name}] {nameof(instance.RequestRegister)} rejected", this);
            }
        }

        void StaticHolder<IFlowManager<TValue>>.IObserver.InstanceUnregistered(IFlowManager<TValue> instance)
        {
            if (!instance.RequestUnregister(this))
            {
                Debug.LogWarning($"[{name}] {nameof(instance.RequestUnregister)} rejected", this);
            }
        }

        // Member
        private List<(IRegisterer, IDataSource<TValue>)> m_HapticSourceRequestRegisterList = new List<(IRegisterer, IDataSource<TValue>)>();
        private List<(IRegisterer, IDataSource<TValue>)> m_HapticSourceRequestUnregisterList = new List<(IRegisterer, IDataSource<TValue>)>();

        private List<(IRegisterer, IDataSource<TValue>)> m_HapticSourceRegisteredList = new List<(IRegisterer, IDataSource<TValue>)>();
        private List<IDataSource<TValue>> m_HapticSourceList = new List<IDataSource<TValue>>();

        // Method
        private void RefreshSourceList()
        {
            m_HapticSourceList.Clear();

            for (int i = 0; i < m_HapticSourceRegisteredList.Count; i++)
            {
                var target = m_HapticSourceRegisteredList[i].Item2;

                if (!m_HapticSourceList.Contains(target))
                {
                    m_HapticSourceList.Add(target);
                }
            }
        }

        /// <summary>
        /// 基底クラスの初期化を行います
        /// </summary>
        protected void InitializeDefault()
        {

        }

        /// <summary>
        /// FlowManagerへの登録を行います
        /// </summary>
        protected void RegisterDefault()
        {
            FlowManagerGetter<TValue>.Observe(this);
        }

        /// <summary>
        /// FlowManagerからの登録解除を行います
        /// </summary>
        protected void UnregisterDefault()
        {
            FlowManagerGetter<TValue>.Unobserve(this);
        }
    }
}