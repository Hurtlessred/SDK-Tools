using System;
using System.Collections.Generic;
using System.Threading;
using UniRx;

namespace Yggdrasill
{
    public class DisposableHandler
    {
        private string m_Name;
        private CompositeDisposable m_Streams;

        private CancellationTokenSource m_Source;

        public ICollection<IDisposable> Disposer
        {
            get
            {
                if (m_Streams == null) { throw new InvalidOperationException($"DisposableHandler dosen't reset"); }

                return m_Streams;
            }
        }

        public CancellationToken Token
        {
            get
            {
                if (m_Source == null) { throw new InvalidOperationException($"DisposableHandler dosen't reset"); }

                return m_Source.Token;
            }
        }

        public DisposableHandler(string name = "")
        {
            m_Name = name;
        }

        public void Reset()
        {
            DisposeAll();

            m_Streams = new CompositeDisposable();
            m_Source = new CancellationTokenSource();
        }

        public void DisposeAll()
        {
            if (!string.IsNullOrEmpty(m_Name))
            {
                UnityEngine.Debug.Log($"DisposableHandler.DisposeAll : {m_Name}");
            }

            if (m_Streams != null)
            {
                m_Streams.Dispose();
                m_Streams = null;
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