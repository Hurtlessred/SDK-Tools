using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill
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

    public static class ManageableCash
    {
        private static HashSet<IManageable> m_Managebles = new HashSet<IManageable>();

        public static IReadOnlyCollection<IManageable> Managebles => m_Managebles;

        public static void Add(IManageable manageble)
        {
            m_Managebles.Add(manageble);
        }

        public static void Remove(IManageable manageble)
        {
            if (m_Managebles.Contains(manageble))
            {
                m_Managebles.Remove(manageble);
            }
        }

        public static void Clear()
        {
            m_Managebles.Clear();
        }        
    }
}