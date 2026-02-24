using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// FlowManagerの設定を行う静的クラス
    /// </summary>
    public static class FlowManagerSetter<TValue>
    {
        /// <summary>
        /// FlowManagerのinstanceを設定します
        /// </summary>
        /// <param name="instance">設定するinstance</param>
        /// <returns>設定に成功した場合はtrue、それ以外はfalse</returns>
        public static bool TrySetInstance(IFlowManager<TValue> instance)
        {
            return StaticHolder<IFlowManager<TValue>>.TrySetInstance(instance);
        }

        /// <summary>
        /// FlowManagerのinstanceを削除します
        /// </summary>
        /// <param name="instance">削除するinstance</param>
        /// <returns>削除に成功した場合はtrue、それ以外はfalse</returns>
        public static bool TryRemoveInstance(IFlowManager<TValue> instance)
        {
            return StaticHolder<IFlowManager<TValue>>.TryRemoveInstance(instance);
        }

        /// <summary>
        /// FlowManagerのinstanceをリセットします
        /// </summary>
        public static void ResetInstance()
        {
            StaticHolder<IFlowManager<TValue>>.ResetInstance();
        }
    }

    /// <summary>
    /// FlowManagerの取得を行う静的クラス
    /// </summary>
    public static class FlowManagerGetter<TValue>
    {
        /// <summary>
        /// FlowManagerの変更を監視するObserverインターフェース
        /// </summary>
        public interface IObserver : StaticHolder<IFlowManager<TValue>>.IObserver { }

        /// <summary>
        /// FlowManagerのinstanceの取得を試みます
        /// </summary>
        /// <param name="instance">取得したinstance</param>
        /// <returns>取得に成功した場合はtrue、それ以外はfalse</returns>
        public static bool TryGetInstance(out IFlowManager<TValue> instance)
        {
            return StaticHolder<IFlowManager<TValue>>.TryGetInstance(out instance);
        }

        /// <summary>
        /// FlowManagerの変更を監視するobserverを登録します
        /// </summary>
        /// <param name="observer">登録するobserver</param>
        public static void Observe(IObserver observer)
        {
            StaticHolder<IFlowManager<TValue>>.Observe(observer);
        }

        /// <summary>
        /// FlowManagerの変更監視を解除します
        /// </summary>
        /// <param name="observer">解除するobserver</param>
        public static void Unobserve(IObserver observer)
        {
            StaticHolder<IFlowManager<TValue>>.Unobserve(observer);
        }
    }
}