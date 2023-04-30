using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Yggdrasill
{
    public class ManageableMonoBehaviour : MonoBehaviour, IManageable
    {
        public string Name => name;

        private HashSet<IDisposable> m_Disposer = new HashSet<IDisposable>();
        public ICollection<IDisposable> Disposer => m_Disposer;

        private UniTaskCompletionSource m_InitializationStart = new UniTaskCompletionSource();
        public UniTask OnInitializationStart => m_InitializationStart.Task;

        private UniTaskCompletionSource m_InitializationEnd = new UniTaskCompletionSource();
        public UniTask OnInitializationEnd => m_InitializationEnd.Task;

        public bool Initialized => m_InitializationStart.Task.Status == UniTaskStatus.Succeeded && m_InitializationEnd.Task.Status == UniTaskStatus.Succeeded;

        public async UniTask InitializeAsync()
        {
            m_InitializationStart.TrySetResult();

            await OnInitializeAsync();

            m_InitializationEnd.TrySetResult();
        }

        protected virtual UniTask OnInitializeAsync()
        {
            return UniTask.CompletedTask;
        }

        private async void Start()
        {
            await InitializeAsync();
        }

        private UniTaskCompletionSource m_TerminationStart = new UniTaskCompletionSource();
        public UniTask OnTerminationStart => m_TerminationStart.Task;

        private UniTaskCompletionSource m_TerminationEnd = new UniTaskCompletionSource();
        public UniTask OnTerminationEnd => m_TerminationEnd.Task;

        public bool Terminated => m_TerminationStart.Task.Status == UniTaskStatus.Succeeded && m_TerminationEnd.Task.Status == UniTaskStatus.Succeeded;

        public async UniTask TerminateAsync()
        {
            m_TerminationStart.TrySetResult();

            await OnTerminateAsync();

            m_TerminationEnd.TrySetResult();
        }

        protected virtual UniTask OnTerminateAsync()
        {
            return UniTask.CompletedTask;
        }

        private async void OnDestroy()
        {
            await TerminateAsync();
            Dispose();
        }

        private UniTaskCompletionSource m_Disposed = new UniTaskCompletionSource();
        public UniTask OnDispose => m_Disposed.Task;

        private readonly CancellationTokenSource m_SourceWhenDisposing = new CancellationTokenSource();
        public CancellationToken CancelOnDisposing => m_SourceWhenDisposing.Token;

        public bool Disposed => disposedValue;

        private bool disposedValue;

        protected void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                m_SourceWhenDisposing.Cancel();

                m_Disposed.TrySetResult();

                if (disposing)
                {
                    //  マネージド状態を破棄します (マネージド オブジェクト)
                    foreach (var disposable in m_Disposer)
                    {
                        disposable.Dispose();
                    }

                    m_Disposer.Clear();

                    OnDisposeManaged();
                }

                // アンマネージド リソース (アンマネージド オブジェクト) を解放し、ファイナライザーをオーバーライドします
                // 大きなフィールドを null に設定します
                OnDisposeUnmanaged();

                disposedValue = true;
            }
        }

        protected virtual void OnDisposeManaged() { }
        protected virtual void OnDisposeUnmanaged() { }

        // // 'Dispose(bool disposing)' にアンマネージド リソースを解放するコードが含まれる場合にのみ、ファイナライザーをオーバーライドします
        // ~ManageableMonoBehaviour()
        // {
        //     // このコードを変更しないでください。クリーンアップ コードを 'Dispose(bool disposing)' メソッドに記述します
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // このコードを変更しないでください。クリーンアップ コードを 'Dispose(bool disposing)' メソッドに記述します
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}