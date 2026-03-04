using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.DataFlow
{
    /// <summary>
    /// シーケンシャルにDataSourceを登録・切り替えるregistererクラス
    /// </summary>
    public class SequentialSourceRegister<TValue> : MonoBehaviour, IRegisterer
    {
        /// <summary>
        /// indexが範囲外の場合の検証方法を表す列挙型
        /// </summary>
        public enum OutOfIndexValidation
        {
            /// <summary>範囲内に制限</summary>
            Limit,

            /// <summary>ループ</summary>
            Loop,
        }

        private interface ISequence
        {
            IReadOnlyList<DataSourceBase<TValue>> SourceList { get; }

            IReadOnlyList<FlowInputBase<TValue>> InputList { get; }
        }

        /// <summary>
        /// DataSourceのシーケンスを表すクラス
        /// </summary>
        [Serializable]
        public class Sequence : ISequence
        {
            // ISequence
            IReadOnlyList<DataSourceBase<TValue>> ISequence.SourceList => m_SourceList;

            IReadOnlyList<FlowInputBase<TValue>> ISequence.InputList => m_InputList;

            // Member
            [SerializeField]
            private List<DataSourceBase<TValue>> m_SourceList;

            [SerializeField]
            private List<FlowInputBase<TValue>> m_InputList;
        }

        // IRegisterer
        Type IRegisterer.RegistererType => typeof(SequentialRegisterer);

        // Member
        [SerializeField]
        private List<Sequence> m_SequenceList;

        [SerializeField]
        private OutOfIndexValidation m_OutOfIndexValidation = OutOfIndexValidation.Limit;

        [Tooltip("Debug")]
        [SerializeField]
        private int m_CurrentIndex = -1;

        [SerializeField]
        private int m_NextIndex = 0;

        // Unity
        private void Start()
        {
            ValidateNextIndex();
            ApplyIndex();
        }

        // Method
        /// <summary>
        /// 次のsequenceに進みます
        /// </summary>
        [ContextMenu(nameof(Next))]
        public void Next()
        {
            if (!enabled) { return; }

            m_NextIndex++;
            ValidateNextIndex();
            ApplyIndex();
        }

        /// <summary>
        /// 前のsequenceに戻ります
        /// </summary>
        [ContextMenu(nameof(Prev))]
        public void Prev()
        {
            if (!enabled) { return; }

            m_NextIndex--;
            ValidateNextIndex();
            ApplyIndex();
        }

        /// <summary>
        /// 指定したindexのsequenceに変更します
        /// </summary>
        /// <param name="index">変更先のindex</param>
        public void ChangeIndex(int index)
        {
            if (!enabled) { return; }

            m_NextIndex = index;
            ValidateNextIndex();
            ApplyIndex();
        }

        private void ValidateNextIndex()
        {
            switch (m_OutOfIndexValidation)
            {
                case OutOfIndexValidation.Limit:
                    LimitNextIndex();
                    break;

                case OutOfIndexValidation.Loop:
                    LoopNextIndex();
                    break;
            }
        }

        private void LimitNextIndex()
        {
            if (m_NextIndex >= m_SequenceList.Count)
            {
                m_NextIndex = m_SequenceList.Count - 1;
            }
            else if (m_NextIndex < 0)
            {
                m_NextIndex = 0;
            }
        }

        private void LoopNextIndex()
        {
            if (m_NextIndex >= m_SequenceList.Count)
            {
                m_NextIndex = 0;
            }
            else if (m_NextIndex < 0)
            {
                m_NextIndex = m_SequenceList.Count - 1;
            }
        }

        private void ApplyIndex()
        {
            if (m_NextIndex == m_CurrentIndex) { return; }

            Sequence current, next;

            if (m_CurrentIndex < 0)
            {
                current = null;
            }
            else
            {
                current = m_SequenceList[m_CurrentIndex];
            }

            next = m_SequenceList[m_NextIndex];

            Unregister(current);
            Register(next);

            m_CurrentIndex = m_NextIndex;
        }

        private void Register(ISequence sequence)
        {
            if (sequence == null) { return; }

            for (int i = 0; i < sequence.SourceList.Count; i++)
            {
                for (int j = 0; i < sequence.InputList.Count; i++)
                {
                    if (!sequence.InputList[j].RequestRegister(this, sequence.SourceList[i]))
                    {
                        Debug.LogWarning($"[{name}] RequestRegister rejected", this);
                    }
                }
            }
        }

        private void Unregister(ISequence sequence)
        {
            if (sequence == null) { return; }

            for (int i = 0; i < sequence.SourceList.Count; i++)
            {
                for (int j = 0; j < sequence.InputList.Count; i++)
                {
                    if (!sequence.InputList[j].RequestUnregister(this, sequence.SourceList[i]))
                    {
                        Debug.LogWarning($"[{name}] RequestUnregister rejected", this);
                    }
                }
            }
        }
    }
}