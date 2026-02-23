using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// FlowInputの基底クラス
    /// </summary>
    /// <typeparam name="TValue">ハプティクス値の型</typeparam>
    public abstract class FlowInputBase<TValue> : MonoBehaviour, IManageableFlowInput<TValue>
    {
        // ISimpleRegisterable<IDataManager<TKey, TValue>>
        /// <summary>
        /// registryに登録されたときに呼び出されます
        /// </summary>
        /// <param name="registry">登録先のregistry</param>
        public virtual void OnRegistered(IFlowManager<TValue> registry) { }

        /// <summary>
        /// registryから登録解除されたときに呼び出されます
        /// </summary>
        /// <param name="registry">登録解除されたregistry</param>
        public virtual void OnUnregistered(IFlowManager<TValue> registry) { }

        // IManagedRegistry<IDataSource<TValue>>
        /// <summary>
        /// DataSourceの登録を要求します
        /// </summary>
        /// <param name="registerer">登録を要求するregisterer</param>
        /// <param name="source">登録するDataSource</param>
        /// <returns>登録リクエストが受理された場合はtrue、それ以外はfalse</returns>
        public abstract bool RequestRegister(IRegisterer registerer, IDataSource<TValue> source);

        /// <summary>
        /// DataSourceの登録解除を要求します
        /// </summary>
        /// <param name="registerer">登録解除を要求するregisterer</param>
        /// <param name="source">登録解除するDataSource</param>
        /// <returns>登録解除リクエストが受理された場合はtrue、それ以外はfalse</returns>
        public abstract bool RequestUnregister(IRegisterer registerer, IDataSource<TValue> source);

        // IManageableRegistry
        /// <summary>
        /// すべての登録リクエストを承認します
        /// </summary>
        public abstract void ApproveAllRegistrationRequests();

        /// <summary>
        /// すべての登録リクエストを拒否します
        /// </summary>
        public abstract void RejectAllRegistrationRequests();

        /// <summary>
        /// すべての登録解除リクエストを承認します
        /// </summary>
        public abstract void ApproveAllUnregistrationRequests();

        /// <summary>
        /// すべての登録解除リクエストを拒否します
        /// </summary>
        public abstract void RejectAllUnregistrationRequests();

        // IFlowComponent
        /// <summary>
        /// frameの開始時に呼び出されます
        /// </summary>
        public virtual void BeginFrame() { }

        /// <summary>
        /// frameの終了時に呼び出されます
        /// </summary>
        public virtual void EndFrame() { }

        // IFlowInput<TValue>
        /// <summary>
        /// このinputに登録されているDataSourceのリストを取得します
        /// </summary>
        public abstract IReadOnlyList<IDataSource<TValue>> Sources { get; }
    }
}
