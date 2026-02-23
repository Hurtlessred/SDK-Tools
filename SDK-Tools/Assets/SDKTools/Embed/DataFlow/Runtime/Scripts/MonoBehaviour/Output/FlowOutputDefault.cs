using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// FlowOutputのデフォルト実装クラス
    /// </summary>
    /// <typeparam name="TValue">ハプティクス値の型</typeparam>
    public abstract class FlowOutputDefault<TValue> : FlowOutputBase<TValue>, FlowManagerGetter<TValue>.IObserver
    {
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
        private List<(IRegisterer, IDataSource<TValue>)> m_HapticSourceRegisteredList = new List<(IRegisterer, IDataSource<TValue>)>();
        private List<IDataSource<TValue>> m_HapticSourceList = new List<IDataSource<TValue>>();

        // Method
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