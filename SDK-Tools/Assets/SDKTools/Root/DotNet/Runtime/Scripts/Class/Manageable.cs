using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;

namespace SDKTools
{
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
}