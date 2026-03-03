using System;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.CombinedCollider
{
    /// <summary>
    /// CombinedColliderManagerの設定を行う静的クラス
    /// </summary>
    public static class CombinedColliderManagerSetter
    {
        /// <summary>
        /// CombinedColliderManagerのinstanceを設定します
        /// </summary>
        /// <param name="instance">設定するinstance</param>
        /// <returns>設定に成功した場合はtrue、それ以外はfalse</returns>
        public static bool TrySetInstance(ICombinedColliderManager instance)
        {
            return StaticHolder<ICombinedColliderManager>.TrySetInstance(instance);
        }

        /// <summary>
        /// CombinedColliderManagerのinstanceを削除します
        /// </summary>
        /// <param name="instance">削除するinstance</param>
        /// <returns>削除に成功した場合はtrue、それ以外はfalse</returns>
        public static bool TryRemoveInstance(ICombinedColliderManager instance)
        {
            return StaticHolder<ICombinedColliderManager>.TryRemoveInstance(instance);
        }

        /// <summary>
        /// CombinedColliderManagerのinstanceをリセットします
        /// </summary>
        public static void ResetInstance()
        {
            StaticHolder<ICombinedColliderManager>.ResetInstance();
        }
    }

    /// <summary>
    /// CombinedColliderManagerの取得を行う静的クラス
    /// </summary>
    public static class CombinedColliderManagerGetter
    {
        /// <summary>
        /// CombinedColliderManagerの変更を監視するObserverインターフェース
        /// </summary>
        public interface IObserver : StaticHolder<ICombinedColliderManager>.IObserver { }

        /// <summary>
        /// CombinedColliderManagerのinstanceの取得を試みます
        /// </summary>
        /// <param name="instance">取得したinstance</param>
        /// <returns>取得に成功した場合はtrue、それ以外はfalse</returns>
        public static bool TryGetInstance(out ICombinedColliderManager instance)
        {
            return StaticHolder<ICombinedColliderManager>.TryGetInstance(out instance);
        }

        /// <summary>
        /// CombinedColliderManagerの変更を監視するobserverを登録します
        /// </summary>
        /// <param name="observer">登録するobserver</param>
        public static void Observe(IObserver observer)
        {
            StaticHolder<ICombinedColliderManager>.Observe(observer);
        }

        /// <summary>
        /// CombinedColliderManagerの変更監視を解除します
        /// </summary>
        /// <param name="observer">解除するobserver</param>
        public static void Unobserve(IObserver observer)
        {
            StaticHolder<ICombinedColliderManager>.Unobserve(observer);
        }
    }
}
