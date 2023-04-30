using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Yggdrasill
{
    public abstract class InitializableObject : IInitializable
    {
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
    }

    public abstract class TerminatableObject : ITerminatable
    {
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
    }

    public abstract class DisposableObject : IDisposableEx
    {
        public string Name => GetType().FullName;

        public DisposableObject()
        {
#if UNITY_EDITOR
            DisposableCash.Add(this);
#endif
        }

        private HashSet<IDisposable> m_Disposer = new HashSet<IDisposable>();
        public ICollection<IDisposable> Disposer => m_Disposer;

        public CompositeDisposableHandler DisposableHandler { get; } = new CompositeDisposableHandler();

        private readonly UniTaskCompletionSource m_Disposed = new UniTaskCompletionSource();
        public UniTask OnDispose => m_Disposed.Task;

        private readonly CancellationTokenSource m_SourceOnDisposing = new CancellationTokenSource();
        public CancellationToken CancelOnDisposing => m_SourceOnDisposing.Token;

        public bool Disposed => disposedValue;

        private bool disposedValue;

        protected void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                m_SourceOnDisposing.Cancel();

                if (disposing)
                {
                    //  マネージド状態を破棄します (マネージド オブジェクト)
                    DisposableHandler.DisposeAll();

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
        // ~DisposableObject()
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

    public abstract class ManageableObject : IManageable
    {
        public string Name => GetType().FullName;

        public ManageableObject()
        {
#if UNITY_EDITOR
            ManageableCash.Add(this);
#endif
        }

        private HashSet<IDisposable> m_Disposer = new HashSet<IDisposable>();
        public ICollection<IDisposable> Disposer => m_Disposer;

        public CompositeDisposableHandler DisposableHandler { get; }  = new CompositeDisposableHandler();

        private UniTaskCompletionSource m_InitializationStart = new UniTaskCompletionSource();
        public UniTask OnInitializationStart => m_InitializationStart.Task;

        private UniTaskCompletionSource m_InitializationEnd = new UniTaskCompletionSource();
        public UniTask OnInitializationEnd => m_InitializationEnd.Task;

        public bool Initialized => m_InitializationStart.Task.Status == UniTaskStatus.Succeeded && m_InitializationEnd.Task.Status == UniTaskStatus.Succeeded;

        public async UniTask InitializeAsync()
        {
            if (m_InitializationStart.Task.Status.IsCompleted())
            {
                await OnInitializationEnd;
                return;
            }

            m_InitializationStart.TrySetResult();

            await OnInitializeAsync();

            m_InitializationEnd.TrySetResult();
        }

        protected virtual UniTask OnInitializeAsync()
        {
            return UniTask.CompletedTask;
        }

        private UniTaskCompletionSource m_TerminationStart = new UniTaskCompletionSource();
        public UniTask OnTerminationStart => m_TerminationStart.Task;

        private UniTaskCompletionSource m_TerminationEnd = new UniTaskCompletionSource();
        public UniTask OnTerminationEnd => m_TerminationEnd.Task;

        public bool Terminated => m_TerminationStart.Task.Status == UniTaskStatus.Succeeded && m_TerminationEnd.Task.Status == UniTaskStatus.Succeeded;

        public async UniTask TerminateAsync()
        {
            if (m_TerminationStart.Task.Status.IsCompleted())
            {
                await OnTerminationEnd;
                return;
            }

            m_TerminationStart.TrySetResult();

            await OnTerminateAsync();

            m_TerminationEnd.TrySetResult();
        }

        protected virtual UniTask OnTerminateAsync()
        {
            return UniTask.CompletedTask;
        }

        private readonly UniTaskCompletionSource m_Disposed = new UniTaskCompletionSource();
        public UniTask OnDispose => m_Disposed.Task;

        private readonly CancellationTokenSource m_SourceOnDisposing = new CancellationTokenSource();
        public CancellationToken CancelOnDisposing => m_SourceOnDisposing.Token;

        public bool Disposed => disposedValue;

        private bool disposedValue;

        protected void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                m_SourceOnDisposing.Cancel();

                m_Disposed.TrySetResult();

                if (disposing)
                {
                    //  マネージド状態を破棄します (マネージド オブジェクト)
                    DisposableHandler.DisposeAll();

                    foreach(var disposable in m_Disposer)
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
        // ~ManageableObject()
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