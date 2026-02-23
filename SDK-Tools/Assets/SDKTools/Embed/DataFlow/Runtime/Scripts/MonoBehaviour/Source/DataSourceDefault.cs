using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// HapticSourceのデフォルト実装クラス
    /// </summary>
    /// <typeparam name="TValue">ハプティクス値の型</typeparam>
    public abstract class DataSourceDefault<TValue> : DataSourceBase<TValue>, FlowManagerGetter<TValue>.IObserver
    {
        // HapticManagerGetter.IObserver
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
        private List<(IRegisterer, IFlowInput<TValue>)> m_RegisteredPair = new List<(IRegisterer, IFlowInput<TValue>)>();

        private List<(IRegisterer, IFlowInput<TValue>)> m_OnRegisterPair = new List<(IRegisterer, IFlowInput<TValue>)>();
        private List<(IRegisterer, IFlowInput<TValue>)> m_OnUnregisterPair = new List<(IRegisterer, IFlowInput<TValue>)>();

        private List<IFlowInput<TValue>> m_RegisteringInput = new List<IFlowInput<TValue>>();
        private List<IFlowInput<TValue>> m_RegisteredInput = new List<IFlowInput<TValue>>();

        private List<IFlowInput<TValue>> m_OnRegisterInput = new List<IFlowInput<TValue>>();
        private List<IFlowInput<TValue>> m_OnUnregisterInput = new List<IFlowInput<TValue>>();

        /// <summary>登録されている(registerer, HapticInput)のペアリストを取得します</summary>
        protected IReadOnlyList<(IRegisterer, IFlowInput<TValue>)> RegisteredEvent => m_RegisteredPair;

        /// <summary>このframeで登録された(registerer, HapticInput)のペアリストを取得します</summary>
        protected IReadOnlyList<(IRegisterer, IFlowInput<TValue>)> OnRegisterEvent => m_OnRegisterPair;
        /// <summary>このframeで登録解除された(registerer, HapticInput)のペアリストを取得します</summary>
        protected IReadOnlyList<(IRegisterer, IFlowInput<TValue>)> OnUnregisterEvent => m_OnUnregisterPair;

        /// <summary>登録されているHapticInputのリストを取得します</summary>
        protected IReadOnlyList<IFlowInput<TValue>> RegisteredInput => m_RegisteredInput;

        /// <summary>このframeで登録されたHapticInputのリストを取得します</summary>
        protected IReadOnlyList<IFlowInput<TValue>> OnRegisterInput => m_OnRegisterInput;
        /// <summary>このframeで登録解除されたHapticInputのリストを取得します</summary>
        protected IReadOnlyList<IFlowInput<TValue>> OnUnregisterInput => m_OnUnregisterInput;

        // Method
        /// <inheritdoc/>
        public override bool OnRegistering(IRegisterer registerer, IFlowInput<TValue> input)
        {
            var registration = (registerer, input);

            if (m_RegisteredPair.Contains(registration))
            {
                //if (gameObject != null && input.gameObject != null)
                //{
                //    Debug.LogAssertion($"[{name}] {nameof(DataSourceDefault<TValue>)}.{nameof(OnRegistering)} Unexpected registration (registerer:{registerer.RegistererType.Name}, input:{input.name})", this);
                //}
                return false;
            }

            m_RegisteredPair.Add(registration);
            m_OnRegisterPair.Add(registration);

            RefreshRegisteringInput();

            for (int i = 0; i < m_RegisteringInput.Count; i++)
            {
                if (!m_RegisteredInput.Contains(m_RegisteringInput[i]))
                {
                    m_RegisteredInput.Add(m_RegisteringInput[i]);
                    m_OnRegisterInput.Add(m_RegisteringInput[i]);
                }
            }

            return true;
        }

        /// <inheritdoc/>
        public override bool OnUnregistering(IRegisterer registerer, IFlowInput<TValue> input)
        {
            var registration = (registerer, input);

            if (!m_RegisteredPair.Contains(registration))
            {
                //if (gameObject != null && input.gameObject != null)
                //{
                //    Debug.LogAssertion($"[{name}] {nameof(DataSourceDefault<TValue>)}.{nameof(OnUnregistering)} Unexpected registration (registerer:{registerer.RegistererType.Name}, input:{input.name})", this);
                //}
                return false;
            }

            m_RegisteredPair.Remove(registration);
            m_OnUnregisterPair.Add(registration);

            RefreshRegisteringInput();

            using (Utility.RentCopyedCollection(m_RegisteredInput, out var registered))
            {
                for (int i = 0; i < registered.Length; i++)
                {
                    if (!m_RegisteringInput.Contains(registered[i]))
                    {
                        m_RegisteredInput.Remove(registered[i]);
                        m_OnUnregisterInput.Add(registered[i]);
                    }
                }
            }

            return true;
        }

        private void RefreshRegisteringInput()
        {
            m_RegisteringInput.Clear();

            for (int i = 0; i < m_RegisteredPair.Count; i++)
            {
                if (!m_RegisteringInput.Contains(m_RegisteredPair[i].Item2))
                {
                    m_RegisteringInput.Add(m_RegisteredPair[i].Item2);
                }
            }
        }

        /// <inheritdoc/>
        public override void EndFrame()
        {
            m_OnRegisterPair.Clear();
            m_OnUnregisterPair.Clear();

            m_OnRegisterInput.Clear();
            m_OnUnregisterInput.Clear();
        }

        /// <summary>
        /// デフォルト実装の初期化を行います
        /// </summary>
        protected void InitializeDefault()
        {

        }

        /// <summary>
        /// HapticManagerへの登録を行います
        /// </summary>
        protected void RegisterDefault()
        {
            FlowManagerGetter<TValue>.Observe(this);
        }

        /// <summary>
        /// HapticManagerからの登録解除を行います
        /// </summary>
        protected void UnregisterDefault()
        {
            FlowManagerGetter<TValue>.Unobserve(this);
        }
    }
}