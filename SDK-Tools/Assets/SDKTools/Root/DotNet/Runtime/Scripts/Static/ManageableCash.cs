using System.Collections;
using System.Collections.Generic;

namespace SDKTools
{
    public static class DisposableCash
    {
        private static HashSet<IDisposableEx> m_Disposables = new HashSet<IDisposableEx>();

        public static IReadOnlyCollection<IDisposableEx> Disposables => m_Disposables;

        public static void Add(IDisposableEx disposable)
        {
            m_Disposables.Add(disposable);
        }

        public static void Remove(IDisposableEx disposable)
        {
            if (m_Disposables.Contains(disposable))
            {
                m_Disposables.Remove(disposable);
            }
        }

        public static void Clear()
        {
            m_Disposables.Clear();
        }
    }
}