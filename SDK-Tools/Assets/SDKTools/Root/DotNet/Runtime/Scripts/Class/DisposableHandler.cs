using System;
using System.Collections.Generic;
using System.Threading;


namespace SDKTools
{
    public class DisposableHandler
    {
        private CompositeDisposable m_Disposables;
        private CancellationTokenSource m_Source;

        public ICollection<IDisposable> Disposer
        {
            get
            {
                if (m_Disposables == null) { throw new InvalidOperationException($"{nameof(DisposableHandler)} dosen't reset"); }

                return m_Disposables;
            }
        }

        public CancellationToken Token
        {
            get
            {
                if (m_Source == null) { throw new InvalidOperationException($"{nameof(DisposableHandler)} dosen't reset"); }

                return m_Source.Token;
            }
        }

        public void Reset()
        {
            DisposeAll();

            m_Disposables = new CompositeDisposable();
            m_Source = new CancellationTokenSource();
        }

        public void DisposeAll()
        {
            if (m_Disposables != null)
            {
                m_Disposables.Dispose();
                m_Disposables = null;
            }

            if (m_Source != null)
            {
                m_Source.Cancel();

                m_Source.Dispose();
                m_Source = null;
            }
        }
    }
}