using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// トリガー（Collider）の登録を管理する静的クラス
    /// </summary>
    public static class TriggerRegisterer<TValue>
    {
        /// <summary>
        /// このregistererが扱う型を取得します
        /// </summary>
        public static Type Type => typeof(Collider);


        // FlowInput
        private static Dictionary<Collider, IFlowInput<TValue>> m_FlowInputDictionary = new Dictionary<Collider, IFlowInput<TValue>>();

        /// <summary>
        /// ColliderにFlowInputを登録します
        /// </summary>
        /// <param name="collider">登録するCollider</param>
        /// <param name="input">関連付けるFlowInput</param>
        public static void RegisterInput(Collider collider, IFlowInput<TValue> input)
        {
            if (!m_FlowInputDictionary.ContainsKey(collider))
            {
                m_FlowInputDictionary.Add(collider, input);
            }
        }

        /// <summary>
        /// ColliderからFlowInputの登録を解除します
        /// </summary>
        /// <param name="collider">登録解除するCollider</param>
        public static void UnregisterInput(Collider collider)
        {
            if (m_FlowInputDictionary.ContainsKey(collider))
            {
                m_FlowInputDictionary.Remove(collider);
            }
        }

        /// <summary>
        /// Colliderに関連付けられたFlowInputの取得を試みます
        /// </summary>
        /// <typeparam name="TValue">ハプティクス値の型</typeparam>
        /// <param name="collider">検索するCollider</param>
        /// <param name="input">取得したFlowInput</param>
        /// <returns>inputが見つかった場合はtrue、それ以外はfalse</returns>
        public static bool TryGetInput(Collider collider, out IFlowInput<TValue> input)
        {
            return m_FlowInputDictionary.TryGetValue(collider, out input);
        }


        // DataSource
        private static Dictionary<Collider, IDataSource<TValue>> m_DataSourceDictionary = new Dictionary<Collider, IDataSource<TValue>>();

        /// <summary>
        /// ColliderにFlowInputを登録します
        /// </summary>
        /// <param name="collider">登録するCollider</param>
        /// <param name="source">関連付けるFlowInput</param>
        public static void RegisterSource(Collider collider, IDataSource<TValue> source)
        {
            if (!m_DataSourceDictionary.ContainsKey(collider))
            {
                m_DataSourceDictionary.Add(collider, source);
            }
        }

        /// <summary>
        /// ColliderからFlowInputの登録を解除します
        /// </summary>
        /// <param name="collider">登録解除するCollider</param>
        public static void UnregisterSource(Collider collider)
        {
            if (m_DataSourceDictionary.ContainsKey(collider))
            {
                m_DataSourceDictionary.Remove(collider);
            }
        }

        /// <summary>
        /// Colliderに関連付けられたFlowInputの取得を試みます
        /// </summary>
        /// <typeparam name="TValue">ハプティクス値の型</typeparam>
        /// <param name="collider">検索するCollider</param>
        /// <param name="source">取得したFlowInput</param>
        /// <returns>inputが見つかった場合はtrue、それ以外はfalse</returns>
        public static bool TryGetSource(Collider collider, out IDataSource<TValue> source)
        {
            return m_DataSourceDictionary.TryGetValue(collider, out source);
        }
    }

    public static class SequentialRegisterer
    {

    }
}