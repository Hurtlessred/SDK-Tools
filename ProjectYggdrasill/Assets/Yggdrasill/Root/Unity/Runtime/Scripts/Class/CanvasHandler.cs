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
    public class CanvasHandler : DisposableObject
    {
        private Canvas m_Canvas;

        private int m_InvokeCount = 0;

        private bool m_CanvasEnabled;

        private HashSet<CancellationTokenSource> m_Cancellations = new HashSet<CancellationTokenSource>();

        public bool Enabled
        {
            get => m_CanvasEnabled;
            set
            {
                m_CanvasEnabled = value;
                UpdateEnabled();
            }
        }

        public CanvasHandler(Canvas canvas)
        {
            m_Canvas = canvas;
            m_CanvasEnabled = m_Canvas.enabled;

            ResetValues();

            m_Canvas.OnDestroyAsObservable().Subscribe(_ => CancelAll()).AddTo(Disposer);
        }

        public CanvasHandler(Canvas canvas, bool enabled)
        {
            m_Canvas = canvas;
            m_CanvasEnabled = enabled;

            ResetValues();

            m_Canvas.OnDestroyAsObservable().Subscribe(_ => CancelAll()).AddTo(Disposer);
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
            m_Canvas.enabled = m_CanvasEnabled;
            m_InvokeCount = 0;
        }

        public void Reset()
        {
            CancelAll();
            ResetValues();
        }

        public async UniTask InvokeEnableOneTimeAsync(TimeSpan dulation)
        {
            var source = new CancellationTokenSource();

            try
            {
                m_Cancellations.Add(source);

                m_InvokeCount++;
                UpdateEnabled();

                await UniTask.Delay(dulation, cancellationToken: source.Token);
            }
            catch (OperationCanceledException)
            {
                Debug.LogWarning($"{nameof(CanvasHandler)}.{nameof(InvokeEnableOneTimeAsync)} canceled", m_Canvas);
            }
            finally
            {
                m_InvokeCount--;
                UpdateEnabled();

                m_Cancellations.Remove(source);
            }
        }

        private void UpdateEnabled()
        {
            if (m_Canvas == null)
            {
                Debug.LogWarning($"{nameof(CanvasHandler)} : m_Canvas is null");
                return;
            }

            if (m_InvokeCount > 0)
            {
                m_Canvas.enabled = true;
            }
            else
            {
                m_Canvas.enabled = m_CanvasEnabled;
            }
        }
    }
}