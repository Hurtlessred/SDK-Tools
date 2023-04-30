using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace Yggdrasill
{
    public class SelectableHandler : DisposableObject
    {
        private Selectable m_Selectable;

        private int m_InvokeCount = 0;

        private bool m_SelectableInteractable;

        private HashSet<CancellationTokenSource> m_Cancellations = new HashSet<CancellationTokenSource>();

        public bool Interactable
        {
            get => m_SelectableInteractable;
            set
            {
                m_SelectableInteractable = value;
                UpdateDisabled();
            }
        }

        public SelectableHandler(Selectable selectable)
        {
            m_Selectable = selectable;
            m_SelectableInteractable = m_Selectable.interactable;

            ResetValues();

            m_Selectable.OnDestroyAsObservable().Subscribe(_ => CancelAll()).AddTo(Disposer);
        }

        public SelectableHandler(Selectable selectable, bool interactable)
        {
            m_Selectable = selectable;
            m_SelectableInteractable = interactable;

            ResetValues();

            m_Selectable.OnDestroyAsObservable().Subscribe(_ => CancelAll()).AddTo(Disposer);
        }

        protected override void OnDisposeManaged()
        {
            base.OnDisposeManaged();

            CancelAll();
        }

        private void CancelAll()
        {
            foreach (var source in m_Cancellations)
            {
                source.Cancel();
            }

            m_Cancellations.Clear();
        }

        private void ResetValues()
        {
            m_Selectable.interactable = m_SelectableInteractable;
            m_InvokeCount = 0;
        }

        public void Reset()
        {
            CancelAll();
            ResetValues();
        }

        public async UniTask InvokeDisableOneTimeAsync(TimeSpan dulation)
        {
            var source = new CancellationTokenSource();

            try
            {
                m_Cancellations.Add(source);

                m_InvokeCount++;
                UpdateDisabled();

                await UniTask.Delay(dulation, cancellationToken: source.Token);
            }
            catch (OperationCanceledException)
            {
                Debug.LogWarning($"{nameof(SelectableHandler)}.{nameof(InvokeDisableOneTimeAsync)} canceled", m_Selectable);
            }
            finally
            {
                m_InvokeCount--;
                UpdateDisabled();

                m_Cancellations.Remove(source);
            }
        }

        private void UpdateDisabled()
        {
            if (m_Selectable == null)
            {
                Debug.LogWarning($"{nameof(SelectableHandler)} : m_Selectable is null");
                return;
            }

            if (m_InvokeCount > 0)
            {
                m_Selectable.interactable = false;
            }
            else
            {
                m_Selectable.interactable = m_SelectableInteractable;
            }
        }
    }
}