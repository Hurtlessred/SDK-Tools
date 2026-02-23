using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace SDKTools.DataFlow
{
    // FlowManager
    /// <summary>
    /// ハプティクスシステムの中央管理を行うインターフェース
    /// </summary>
    public interface IFlowManager<TValue> : ISimpleRegistry<IManageableFlowInput<TValue>>, ISimpleRegistry<IFlowOutput<TValue>>, ISimpleRegistry<IDataSource<TValue>>
    {
        IReadOnlyList<IFlowInput<TValue>> Inputs { get; }
		IReadOnlyList<IFlowOutput<TValue>> Outputs { get; }
		IReadOnlyList<IDataSource<TValue>> Sources { get; }
    }

    /// <summary>
    /// ハプティクス値を収集するcollectorのインターフェース
    /// </summary>
    /// <typeparam name="TValue">ハプティクス値の型</typeparam>
    public interface IValueCollector<TValue>
    {
        /// <summary>
        /// 値をcollectionに追加します
        /// </summary>
        /// <param name="value">追加する値</param>
        void AddValue(TValue value);
    }

    /// <summary>
    /// HapticComponentの基本インターフェース
    /// </summary>
    public interface IFlowComponent
    {
        /// <summary>
        /// フレームの開始時に呼び出されます
        /// </summary>
        void BeginFrame();

        /// <summary>
        /// フレームの終了時に呼び出されます
        /// </summary>
        void EndFrame();
    }

	// FlowInput
	/// <summary>
	/// 型パラメータを持つHapticInputのインターフェース
	/// </summary>
	/// <typeparam name="TValue">ハプティクス値の型</typeparam>
	public interface IFlowInput<TValue> : IFlowComponent, ISimpleRegisterable<IFlowManager<TValue>>, IManagedRegistry<IDataSource<TValue>>
    {
        /// <summary>
        /// このinputに登録されているsourceのリストを取得します
        /// </summary>
        IReadOnlyList<IDataSource<TValue>> Sources { get; }
    }

    /// <summary>
    /// 管理可能なHapticInputのインターフェース
    /// </summary>
    /// <typeparam name="TValue">ハプティクス値の型</typeparam>
    public interface IManageableFlowInput<TValue> : IFlowInput<TValue>, IManageableRegistry
    {

    }

    // FlowOutput
    /// <summary>
    /// 型パラメータを持つHapticOutputのインターフェース
    /// </summary>
    /// <typeparam name="TValue">ハプティクス値の型</typeparam>
    public interface IFlowOutput<TValue> : IFlowComponent, ISimpleRegisterable<IFlowManager<TValue>>
    {
        /// <summary>
        /// 収集された値のリストをoutput deviceに配信します
        /// </summary>
        /// <param name="list">配信する値のリスト</param>
        public void DistributeValues(IReadOnlyList<TValue> list);
    }
    
    // DataSource
    /// <summary>
    /// 型パラメータを持つHapticSourceのインターフェース
    /// </summary>
    /// <typeparam name="TValue">ハプティクス値の型</typeparam>
    public interface IDataSource<TValue> : IFlowComponent, ISimpleRegisterable<IFlowManager<TValue>>, IManagedRegisterable<IFlowInput<TValue>>
    {
        /// <summary>
        /// ハプティクス値を収集してcollectorに追加します
        /// </summary>
        /// <param name="input">input</param>
        /// <param name="collector">collectorインスタンス</param>
        public void CollectValues(IFlowInput<TValue> input, IValueCollector<TValue> collector);
    }
}