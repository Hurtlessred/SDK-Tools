using UnityEngine;

namespace SDKTools.DataFlow
{
    /// <summary>
    /// DataSourceの基底クラス
    /// </summary>
    /// <typeparam name="TValue">値の型</typeparam>
    public abstract class DataSourceBase<TValue> : MonoBehaviour, IDataSource<TValue>
    {
        // ISimpleRegisterable<IFlowManager<TValue>>
        /// <summary>
        /// FlowManagerに登録されたときに呼び出されます
        /// </summary>
        /// <param name="registry">登録先のFlowManager</param>
        public virtual void OnRegistered(IFlowManager<TValue> registry)
        { }

        /// <summary>
        /// FlowManagerから登録解除されたときに呼び出されます
        /// </summary>
        /// <param name="registry">登録解除されたFlowManager</param>
        public virtual void OnUnregistered(IFlowManager<TValue> registry)
        { }

        // IManagedRegisterable<IFlowInput<TValue>>
        /// <summary>
        /// FlowInputへの登録が要求される前に呼び出されます
        /// </summary>
        /// <param name="registerer">登録を要求するregisterer</param>
        /// <param name="input">登録先のFlowInput</param>
        /// <returns>登録を許可する場合はtrue、拒否する場合はfalse</returns>
        public abstract bool OnRegistering(IRegisterer registerer, IFlowInput<TValue> input);

        /// <summary>
        /// FlowInputからの登録解除が要求される前に呼び出されます
        /// </summary>
        /// <param name="registerer">登録解除を要求するregisterer</param>
        /// <param name="input">登録解除されるFlowInput</param>
        /// <returns>登録解除を許可する場合はtrue、拒否する場合はfalse</returns>
        public abstract bool OnUnregistering(IRegisterer registerer, IFlowInput<TValue> input);

        /// <summary>
        /// FlowInputに登録されたときに呼び出されます
        /// </summary>
        /// <param name="registerer">登録を要求したregisterer</param>
        /// <param name="input">登録先のFlowInput</param>
        public virtual void OnRegistered(IRegisterer registerer, IFlowInput<TValue> input)
        { }

        /// <summary>
        /// FlowInputから登録解除されたときに呼び出されます
        /// </summary>
        /// <param name="registerer">登録解除を要求したregisterer</param>
        /// <param name="input">登録解除されたFlowInput</param>
        public virtual void OnUnregistered(IRegisterer registerer, IFlowInput<TValue> input)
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

        // IDataSource<TValue>
        /// <summary>
        /// データ値を収集してcollectorに追加します
        /// </summary>
        /// <param name="input">値の収集元となるFlowInput</param>
        /// <param name="collector">値を追加するcollector</param>
        public abstract void CollectValues(IFlowInput<TValue> input, IValueCollector<TValue> collector);
    }
}