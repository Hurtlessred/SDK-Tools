using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.DataFlow
{
    /// <summary>
    /// FlowOutputの基底クラス
    /// </summary>
    /// <typeparam name="TValue">値の型</typeparam>
    public abstract class FlowOutputBase<TValue> : MonoBehaviour, IFlowOutput<TValue>
    {
        // ISimpleRegisterable<IFlowManager<TValue>>
        /// <summary>
        /// registryに登録されたときに呼び出されます
        /// </summary>
        /// <param name="registry">登録先のregistry</param>
        public virtual void OnRegistered(IFlowManager<TValue> registry)
        { }

        /// <summary>
        /// registryから登録解除されたときに呼び出されます
        /// </summary>
        /// <param name="registry">登録解除されたregistry</param>
        public virtual void OnUnregistered(IFlowManager<TValue> registry)
        { }

        // IFlowComponent
        /// <summary>
        /// frameの開始時に呼び出されます
        /// </summary>
        public virtual void BeginFrame()
        { }

        /// <summary>
        /// frameの終了時に呼び出されます
        /// </summary>
        public virtual void EndFrame()
        { }

        // IFlowOutput<TValue>
        public abstract void DistributeValues(IReadOnlyList<TValue> list);
    }
}