using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// DataInputのデフォルト実装クラス
    /// </summary>
    /// <typeparam name="TValue">値の型</typeparam>
    public abstract class FlowInputDefault<TValue> : FlowInputBase<TValue>, FlowManagerGetter<TValue>.IObserver
    {
        // IManagedRegistry<IDataSource<TValue>>
        /// <inheritdoc/>
        public override bool RequestRegister(IRegisterer registerer, IDataSource<TValue> source)
        {
            var registration = (registerer, source);

            if (m_SourceRequestRegisterList.Contains(registration) || m_SourceRegisteredList.Contains(registration)) { return false; }

            if (!source.OnRegistering(registerer, this))
            {
                Debug.LogWarning($"[{name}] {nameof(RequestRegister)} rejected at source", this);
                return false;
            }

            m_SourceRequestRegisterList.Add(registration);
            return true;
        }

        /// <inheritdoc/>
        public override bool RequestUnregister(IRegisterer registerer, IDataSource<TValue> source)
        {
            var unregistration = (registerer, source);

            if (m_SourceRequestUnregisterList.Contains(unregistration) || !m_SourceRegisteredList.Contains(unregistration)) { return false; }

            if (!source.OnUnregistering(registerer, this))
            {
                Debug.LogWarning($"[{name}] {nameof(RequestUnregister)} rejected at source", this);
                return false;
            }

            m_SourceRequestUnregisterList.Add(unregistration);
            return true;
        }

        // IManageableRegistry
        /// <inheritdoc/>
        public override void ApproveAllRegistrationRequests()
        {
            if (m_SourceRequestRegisterList.Count == 0) { return; }

            for (int i = 0; i < m_SourceRequestRegisterList.Count; i++)
            {
                var registration = m_SourceRequestRegisterList[i];

                (var registerer, var source) = registration;

                m_SourceRegisteredList.Add(registration);
                source.OnRegistered(registerer, this);
            }

            m_SourceRequestRegisterList.Clear();

            RefreshSourceList();
        }

        /// <inheritdoc/>
        public override void RejectAllRegistrationRequests()
        {
            m_SourceRequestRegisterList.Clear();

            Debug.LogWarning($"[{name}] {nameof(RequestRegister)} rejected at manager", this);
        }

        /// <inheritdoc/>
        public override void ApproveAllUnregistrationRequests()
        {
            if (m_SourceRequestUnregisterList.Count == 0) { return; }

            for (int i = 0; i < m_SourceRequestUnregisterList.Count; i++)
            {
                var unregistration = m_SourceRequestUnregisterList[i];

                (var registerer, var source) = unregistration;

                m_SourceRegisteredList.Remove(unregistration);
                source.OnUnregistered(registerer, this);
            }

            m_SourceRequestUnregisterList.Clear();

            RefreshSourceList();
        }

        /// <inheritdoc/>
        public override void RejectAllUnregistrationRequests()
        {
            m_SourceRequestUnregisterList.Clear();

            Debug.LogWarning($"[{name}] {nameof(RequestUnregister)} rejected at manager", this);
        }

        // IFlowInput<TValue>
        public override IReadOnlyList<IDataSource<TValue>> Sources => m_DataSourceList;

        // FlowManagerGetter<TValue>.IObserver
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
        private List<(IRegisterer, IDataSource<TValue>)> m_SourceRequestRegisterList = new List<(IRegisterer, IDataSource<TValue>)>();
        private List<(IRegisterer, IDataSource<TValue>)> m_SourceRequestUnregisterList = new List<(IRegisterer, IDataSource<TValue>)>();

        private List<(IRegisterer, IDataSource<TValue>)> m_SourceRegisteredList = new List<(IRegisterer, IDataSource<TValue>)>();
        private List<IDataSource<TValue>> m_DataSourceList = new List<IDataSource<TValue>>();

        // Method
        private void RefreshSourceList()
        {
            m_DataSourceList.Clear();

            for (int i = 0; i < m_SourceRegisteredList.Count; i++)
            {
                var target = m_SourceRegisteredList[i].Item2;

                if (!m_DataSourceList.Contains(target))
                {
                    m_DataSourceList.Add(target);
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