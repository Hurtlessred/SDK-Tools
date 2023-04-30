using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Yggdrasill
{
    public class SelectableHelper
    {
        private Selectable m_Selectable;

        private int m_InvokeCount = 0;

        private bool m_Interactable;

        public bool Interactable
        {
            get => m_Interactable;
            set
            {
                m_Interactable = value;
                UpdateDisable();
            }
        }

        public SelectableHelper(Selectable selectable)
        {
            m_Selectable = selectable;
            m_Interactable = selectable.interactable;
        }

        public async UniTask InvokeDisableOneTimeAsync(TimeSpan dulation)
        {
            try
            {
                m_InvokeCount++;
                UpdateDisable();

                await UniTask.Delay(dulation, cancellationToken: m_Selectable.GetCancellationTokenOnDestroy());

                m_InvokeCount--;
                UpdateDisable();
            }
            catch(OperationCanceledException)
            {
                Debug.LogWarning($"InvokeDisableOnTimeAsync canceled", m_Selectable);
            }
        }

        private void UpdateDisable()
        {
            if (m_Selectable == null)
            {
                Debug.LogWarning($"SelectableHelper : m_Selectable is null");
                return;
            }

            if (m_InvokeCount > 0)
            {
                m_Selectable.interactable = false;
            }
            else
            {
                m_Selectable.interactable = Interactable;
            }
        }
    }
}